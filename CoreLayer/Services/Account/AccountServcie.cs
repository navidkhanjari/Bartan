using CoreLayer.Software;
using CoreLayer.Utilities;
using CoreLayer.Utilities.Security;
using CoreLayer.Utilities.Senders;
using CoreLayer.ViewModels.Account;
using CoreLayer.ViewModels.Account.Address;
using CoreLayer.ViewModels.Filter;
using DataLayer.Entities.Users;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace CoreLayer.Services.Account
{
    public class AccountServcie : IAccountService
    {
        #region (Dependency Injection)
        private readonly DataLayer.Context.ApplicationContext Context;
        private readonly IViewRenderService ViewRenderService;
        private readonly ISmsSender SmsSender;
        public AccountServcie(DataLayer.Context.ApplicationContext context, IViewRenderService viewRenderService, ISmsSender smsSender)
        {
            Context = context;
            ViewRenderService = viewRenderService;
            SmsSender = smsSender;
        }
        #endregion

        #region (Register User)
        public async Task<RegisterUserResult> Register(RegisterViewModel RegisterViewModel)
        {
            try
            {
                DataLayer.Entities.Users.User UserExist = await Context.Users
                    .Where(U => U.UserName == RegisterViewModel.UserName || U.Mobile == RegisterViewModel.Mobile)
                    .FirstOrDefaultAsync();

                if (UserExist != null)
                {
                    #region (User Exist)
                    return RegisterUserResult.UserExist;
                    #endregion
                }

                #region (Add User)
                DataLayer.Entities.Users.User User = new DataLayer.Entities.Users.User();

                User.UserName = RegisterViewModel.UserName.Trim().ToLower().SanitizeText();
                User.Password = Hash.EncodeToMd5(RegisterViewModel.Password);
                User.Mobile = RegisterViewModel.Mobile.Trim();
                User.Active = true;
                User.Type = DataLayer.Entities.Users.UserType.Member;

                User.CreatedDate = DateTime.Now;
                User.CreatedBy = "SYSTEM";

                Context.Users.Add(User);

                await Context.SaveChangesAsync();
                #endregion

                #region (Add User Permission)
                DataLayer.Entities.Users.UserPermission UserPermission = new DataLayer.Entities.Users.UserPermission();

                UserPermission.UserId = User.Id;
                UserPermission.Permission = DataLayer.Entities.Users.Permission.User;

                UserPermission.CreatedDate = DateTime.Now;
                UserPermission.CreatedBy = "SYSTEM";
                #endregion

                Context.UserPermissions.Add(UserPermission);

                await Context.SaveChangesAsync();
            }
            catch (Exception Exception)
            {
                #region (Run Time Error)
                Log.AddError(Exception.Message);

                return RegisterUserResult.Error;
                #endregion
            }

            Log.AddInformation("Register User Done!");

            return RegisterUserResult.Success;
        }
        #endregion

        #region (Login User)
        public async Task<LoginUserResult> Login(LoginViewModel loginViewModel)
        {
            try
            {
                var smsCode = CodeGenerator.GenerateRandomFourDigitCode();

                var user = await Context.Users.SingleOrDefaultAsync(U => U.Mobile == loginViewModel.Mobile.Trim());

                if (user == null)
                {
                    #region (Register User)
                    #region (Add User)
                    User newUser = new User();

                    newUser.UserName = loginViewModel.Mobile;
                    newUser.Password = Hash.EncodeToMd5(loginViewModel.Mobile);
                    newUser.Mobile = loginViewModel.Mobile.Trim();

                    newUser.SmsCode = smsCode;
                    newUser.LastSmsCodeTime = DateTime.Now.AddMinutes(5);

                    Context.Users.Add(newUser);

                    await Context.SaveChangesAsync();
                    #endregion

                    #region (Add User Permission)
                    UserPermission UserPermission = new UserPermission();

                    UserPermission.UserId = newUser.Id;
                    UserPermission.Permission = DataLayer.Entities.Users.Permission.User;
                    #endregion

                    Context.UserPermissions.Add(UserPermission);

                    await Context.SaveChangesAsync();

                    //ارسال اس ام اس کد برای ورود
                    SmsSender.SendSms(smsCode, newUser.Mobile, SmsType.RegisterLogin);

                    return LoginUserResult.UserRegisteredAndSmsSended;
                    #endregion
                }
                else
                {
                    //اگر کاربر کد اس ام اس بفرسته یعنی تایید لاگینه اگر نه باید براش کد بفرستیم
                    if (loginViewModel.OneTimeUseCode == null)
                    {
                        #region ( Sms From User Not Sended )
                        if (!user.Active)
                        {
                            #region (Not Activated)
                            return LoginUserResult.UserNotActivated;
                            #endregion
                        }

                        user.SmsCode = smsCode;
                        user.LastSmsCodeTime = DateTime.Now.AddMinutes(5);

                        Context.Update(user);
                        await Context.SaveChangesAsync();

                        //ارسال اس ام اس کد برای ورود
                        SmsSender.SendSms(smsCode, user.Mobile, SmsType.RegisterLogin);

                        return LoginUserResult.UserAlreadyRegisteredAndSmsSended;
                        #endregion
                    }
                    else
                    {
                        //چک بشه تایم اس ام اس مونده یا نه بعدشم اگر اکیب بود با موفقیت لاکین میشه

                        #region ( Sms From User Sended )

                        if (user.SmsCode != loginViewModel.OneTimeUseCode)
                        {
                            return LoginUserResult.SmsCodeIsWrong;
                        }

                        if (user.LastSmsCodeTime < DateTime.Now)
                        {
                            return LoginUserResult.SmsCodeIsOutDated;
                        }

                        user.LastLogin = DateTime.Now;

                        Context.Update(user);
                        await Context.SaveChangesAsync();

                        return LoginUserResult.Success;
                        #endregion
                    }
                }
            }
            catch (Exception Exception)
            {
                #region (Run Time Error)
                Log.AddError(Exception.Message);

                return LoginUserResult.Error;
                #endregion
            }
        }
        #endregion

        #region (Forgot Password)
        public async Task<ForgotPasswordResult> ForgotPasswordAsync(ForgotPasswordViewModel ForgotPasswordViewModel)
        {
            try
            {
                DataLayer.Entities.Users.User User = await GetUserByMobileAsync(ForgotPasswordViewModel.Mobile.Trim());

                if (User == null)
                {
                    return ForgotPasswordResult.NotExist;
                }

                string newpassword = TextHelper.RandomString();

                User.Password = Hash.EncodeToMd5(newpassword);

                Context.Update(User);

                await Context.SaveChangesAsync();

                SmsSender.SendSms($"{newpassword}", User.Mobile, SmsType.ConfirmedOrderFromUnAuthorizedUser);

                return ForgotPasswordResult.Success;
            }
            catch (Exception Exception)
            {
                #region (Run Time Error)
                Log.AddError(Exception.Message);

                return ForgotPasswordResult.Error;
                #endregion
            }
        }
        #endregion


        #region (Get User)
        #region (By Id)
        #region (Async)
        public async Task<DataLayer.Entities.Users.User> GetUserByIdAsync(int Id)
        {
            try
            {
                DataLayer.Entities.Users.User User = await Context.Users.Include(U => U.Address).Where(U => U.Id == Id).SingleOrDefaultAsync();

                return User;
            }
            catch (Exception Exception)
            {
                #region (Run Time Error)
                Log.AddError(Exception.Message);

                return null;
                #endregion
            }
        }
        #endregion

        #region (Sync)
        public DataLayer.Entities.Users.User GetUserByIdSync(int Id)
        {
            try
            {
                DataLayer.Entities.Users.User User = Context.Users.Where(U => U.Id == Id).SingleOrDefault();

                return User;
            }
            catch (Exception Exception)
            {
                #region (Run Time Error)
                Log.AddError(Exception.Message);

                return null;
                #endregion
            }
        }
        #endregion

        #region (Datail)
        public async Task<DataLayer.Entities.Users.User> GetUserDatailAsync(int Id)
        {
            try
            {
                DataLayer.Entities.Users.User User = await Context.Users
                    .Include(U => U.UserPermissions)
                    .Include(U => U.Address)
                    .Include(U => U.Orders)
                    .Include(U => U.UserDiscounts)
                    .Where(U => U.Id == Id).SingleOrDefaultAsync();

                return User;
            }
            catch (Exception Exception)
            {
                #region (Run Time Error)
                Log.AddError(Exception.Message);

                return null;
                #endregion
            }
        }
        #endregion
        #endregion

        #region (By Mobile)
        public async Task<DataLayer.Entities.Users.User> GetUserByMobileAsync(string Mobile)
        {
            try
            {
                DataLayer.Entities.Users.User User = await Context.Users.Where(U => U.Mobile == Mobile.Trim()).SingleOrDefaultAsync();

                return User;
            }
            catch (Exception Exception)
            {
                #region (Run Time Error)
                Log.AddError(Exception.Message);

                return null;
                #endregion
            }
        }
        #endregion

        #region (By Email)
        public async Task<DataLayer.Entities.Users.User> GetUserByEmailAsync(string Email)
        {
            try
            {
                DataLayer.Entities.Users.User User = await Context.Users.Where(U => U.Email == Email.Trim()).SingleOrDefaultAsync();

                return User;
            }
            catch (Exception Exception)
            {
                #region (Run Time Error)
                Log.AddError(Exception.Message);

                return null;
                #endregion
            }
        }
        #endregion

        #region (By User Name)
        #region (Async)
        public async Task<DataLayer.Entities.Users.User> GetUserByUserNameAsync(string UserName)
        {
            try
            {
                DataLayer.Entities.Users.User User = await Context.Users.Where(U => U.UserName == UserName.Trim()).SingleOrDefaultAsync();

                return User;
            }
            catch (Exception Exception)
            {
                #region (Run Time Error)
                Log.AddError(Exception.Message);

                return null;
                #endregion
            }
        }
        #endregion

        #region (Sync)
        public DataLayer.Entities.Users.User GetUserByUserNameSync(string UserName)
        {
            try
            {
                DataLayer.Entities.Users.User User = Context.Users.Where(U => U.UserName == UserName.Trim()).SingleOrDefault();

                return User;
            }
            catch (Exception Exception)
            {
                #region (Run Time Error)
                Log.AddError(Exception.Message);

                return null;
                #endregion
            }
        }
        #endregion
        #endregion
        #endregion

        #region (Get Users)
        #region (By Filter)
        public UserFilterViewModel GetUsersByFilter(UserFilterViewModel UserFilterViewModel)
        {
            var Query = Context.Users.OrderByDescending(U => U.CreatedDate).AsQueryable();

            if (UserFilterViewModel.FindAll)
            {
                #region (Find All Users)
                UserFilterViewModel.Build(Query.Count()).SetEntities(Query);

                return UserFilterViewModel;
                #endregion
            }

            #region (Filter)
            if (UserFilterViewModel.Name != null)
            {
                Query = Query.Where(U => U.Name.Contains(UserFilterViewModel.Name.Trim()));
            }

            if (UserFilterViewModel.Family != null)
            {
                Query = Query.Where(U => U.Family.Contains(UserFilterViewModel.Family.Trim()));
            }

            if (UserFilterViewModel.UserName != null)
            {
                Query = Query.Where(U => U.UserName.Contains(UserFilterViewModel.UserName.Trim()));
            }

            if (UserFilterViewModel.Email != null)
            {
                Query = Query.Where(U => U.Email.Contains(UserFilterViewModel.Email.Trim()));
            }

            if (UserFilterViewModel.Mobile != null)
            {
                Query = Query.Where(U => U.Mobile.Contains(UserFilterViewModel.Mobile.Trim()));
            }

            if (UserFilterViewModel.Active != null)
            {
                Query = Query.Where(U => U.Active == UserFilterViewModel.Active);
            }

            if (UserFilterViewModel.Type != null)
            {
                Query = Query.Where(U => U.Type == UserFilterViewModel.Type);
            }

            try
            {
                if (UserFilterViewModel.RegisterDateFrom != null)
                {
                    PersianCalendar PersianCalendar = new PersianCalendar();

                    int Year = UserFilterViewModel.RegisterDateFrom.Value.Year;
                    int Month = UserFilterViewModel.RegisterDateFrom.Value.Month;
                    int Day = UserFilterViewModel.RegisterDateFrom.Value.Day;

                    DateTime RegisterDateFrom = PersianCalendar.ToDateTime(Year, Month, Day, 00, 00, 00, 00);

                    Query = Query.Where(U => U.CreatedDate >= RegisterDateFrom);
                }

                if (UserFilterViewModel.RegisterDateTo != null)
                {
                    PersianCalendar PersianCalendar = new PersianCalendar();

                    int Year = UserFilterViewModel.RegisterDateTo.Value.Year;
                    int Month = UserFilterViewModel.RegisterDateTo.Value.Month;
                    int Day = UserFilterViewModel.RegisterDateTo.Value.Day;

                    DateTime RegisterDateTo = PersianCalendar.ToDateTime(Year, Month, Day, 23, 59, 59, 59);

                    Query = Query.Where(U => U.CreatedDate <= RegisterDateTo);
                }
            }
            catch { }
            #endregion

            UserFilterViewModel.Build(Query.Count()).SetEntities(Query);

            return UserFilterViewModel;
        }
        #endregion
        #endregion

        #region (Add User)
        public async Task<AddUserResult> AddUserAsync(AddUserViewModel AddUserViewModel)
        {
            try
            {
                if (AddUserViewModel.Email != null)
                {
                    DataLayer.Entities.Users.User UserByEmail = await GetUserByEmailAsync(AddUserViewModel.Email);

                    if (UserByEmail != null)
                    {
                        #region (User Exist)
                        return AddUserResult.EmailExist;
                        #endregion
                    }
                }

                DataLayer.Entities.Users.User UserByMobile = await GetUserByMobileAsync(AddUserViewModel.Mobile);

                if (UserByMobile != null)
                {
                    #region (User Exist)
                    return AddUserResult.MobileExist;
                    #endregion
                }

                DataLayer.Entities.Users.User UserByUserName = await GetUserByUserNameAsync(AddUserViewModel.UserName);

                if (UserByUserName != null)
                {
                    #region (User Exist)
                    return AddUserResult.UserNameExist;
                    #endregion
                }

                #region (Add User)
                DataLayer.Entities.Users.User User = new DataLayer.Entities.Users.User();

                if (!string.IsNullOrEmpty(AddUserViewModel.Name))
                {
                    User.Name = AddUserViewModel.Name.Trim();
                }

                if (!string.IsNullOrEmpty(AddUserViewModel.Family))
                {
                    User.Family = AddUserViewModel.Family.Trim();
                }

                if (!string.IsNullOrEmpty(AddUserViewModel.Email))
                {
                    User.Email = AddUserViewModel.Email.Trim();
                }

                User.UserName = AddUserViewModel.UserName.Trim().ToLower();
                User.Password = Hash.EncodeToMd5(AddUserViewModel.Password);
                User.Mobile = AddUserViewModel.Mobile;
                User.Type = AddUserViewModel.Type;
                User.Active = true;

                User.CreatedBy = "ADMIN";
                User.CreatedDate = DateTime.Now;

                Context.Users.Add(User);
                #endregion

                await Context.SaveChangesAsync();

                #region (Add User Permission)
                DataLayer.Entities.Users.UserPermission UserPermission = new DataLayer.Entities.Users.UserPermission();

                UserPermission.UserId = User.Id;
                UserPermission.Permission = DataLayer.Entities.Users.Permission.User;

                UserPermission.CreatedDate = DateTime.Now;
                UserPermission.CreatedBy = "SYSTEM";
                #endregion

                Context.UserPermissions.Add(UserPermission);

                await Context.SaveChangesAsync();

                return AddUserResult.Success;
            }
            catch (Exception Exception)
            {
                #region (Run Time Error)
                Log.AddError(Exception.Message);

                return AddUserResult.Error;
                #endregion
            }
        }
        #endregion

        #region (Edit User)
        public async Task<EditUserResult> EditUserAsync(EditUserViewModel EditUserViewModel)
        {
            try
            {
                DataLayer.Entities.Users.User User = await Context.Users.Where(U => U.Id == EditUserViewModel.Id).SingleOrDefaultAsync();

                if (User == null)
                {
                    #region (User Is Null)
                    return EditUserResult.Error;
                    #endregion
                }

                if (EditUserViewModel.Email != null)
                {
                    DataLayer.Entities.Users.User UserByEmail = await GetUserByEmailAsync(EditUserViewModel.Email);

                    if (UserByEmail != null && UserByEmail.Id != EditUserViewModel.Id)
                    {
                        #region (User Exist)
                        return EditUserResult.EmailExist;
                        #endregion
                    }
                }

                DataLayer.Entities.Users.User UserByMobile = await GetUserByMobileAsync(EditUserViewModel.Mobile);

                if (UserByMobile != null && UserByMobile.Id != EditUserViewModel.Id)
                {
                    #region (User Exist)
                    return EditUserResult.MobileExist;
                    #endregion
                }

                DataLayer.Entities.Users.User UserByUserName = await GetUserByUserNameAsync(EditUserViewModel.UserName);

                if (UserByUserName != null && UserByUserName.Id != EditUserViewModel.Id)
                {
                    #region (User Exist)
                    return EditUserResult.UserNameExist;
                    #endregion
                }

                #region (Edit User)
                if (!string.IsNullOrEmpty(EditUserViewModel.Name))
                {
                    User.Name = EditUserViewModel.Name.Trim();
                }
                else
                {
                    User.Name = EditUserViewModel.Name;
                }

                if (!string.IsNullOrEmpty(EditUserViewModel.Family))
                {
                    User.Family = EditUserViewModel.Family.Trim();
                }
                else
                {
                    User.Family = EditUserViewModel.Family;
                }

                if (!string.IsNullOrEmpty(EditUserViewModel.Email))
                {
                    User.Email = EditUserViewModel.Email.Trim();
                }
                else
                {
                    User.Email = EditUserViewModel.Email;
                }

                User.UserName = EditUserViewModel.UserName.Trim().ToLower();
                User.Mobile = EditUserViewModel.Mobile;

                if (!string.IsNullOrEmpty(EditUserViewModel.Password))
                {
                    User.Password = Hash.EncodeToMd5(EditUserViewModel.Password);
                }

                User.Type = EditUserViewModel.Type;

                User.Modified = true;
                User.ModifiedBy = "ADMIN";

                await Context.SaveChangesAsync();
                #endregion

                return EditUserResult.Success;

            }
            catch (Exception Exception)
            {
                #region (Run Time Error)
                Log.AddError(Exception.Message);

                return EditUserResult.Error;
                #endregion
            }
        }
        #endregion

        #region (Remove User)
        public async Task<RemoveUserResult> RemoveUserAsync(int Id)
        {
            DataLayer.Entities.Users.User User = await GetUserByIdAsync(Id);

            if (User == null)
            {
                #region (User Is Null)
                return RemoveUserResult.UserNotFound;
                #endregion
            }

            try
            {
                User.Removed = true;
                User.RemovedBy = "ADMIN";

                await Context.SaveChangesAsync();

                return RemoveUserResult.Success;
            }
            catch (Exception Exception)
            {
                #region (Run Time Error)
                Log.AddError(Exception.Message);

                return RemoveUserResult.Error;
                #endregion
            }
        }
        #endregion

        #region (Delete User)
        public async Task<DeleteUserResult> DeleteUserAsync(int Id)
        {
            DataLayer.Entities.Users.User User = await GetUserByIdAsync(Id);

            if (User == null)
            {
                #region (User Is Null)
                return DeleteUserResult.UserNotFound;
                #endregion
            }

            try
            {
                Context.Users.Remove(User);

                await Context.SaveChangesAsync();

                return DeleteUserResult.Success;
            }
            catch (Exception Exception)
            {
                #region (Run Time Error)
                Log.AddError(Exception.Message);

                return DeleteUserResult.Error;
                #endregion
            }
        }
        #endregion

        #region (Restore User)
        public async Task<RestoreUserResult> RestoreUserAsync(int Id)
        {
            DataLayer.Entities.Users.User User = await GetUserByIdAsync(Id);

            if (User == null)
            {
                #region (User Is Null)
                return RestoreUserResult.UserNotFound;
                #endregion
            }

            try
            {
                User.Removed = false;
                User.RemovedBy = "ADMIN";

                await Context.SaveChangesAsync();

                return RestoreUserResult.Success;
            }
            catch (Exception Exception)
            {
                #region (Run Time Error)
                Log.AddError(Exception.Message);

                return RestoreUserResult.Error;
                #endregion
            }
        }
        #endregion

        #region (Active User)
        public async Task<ActiveUserResult> ActiveUserAsync(int Id)
        {
            try
            {
                DataLayer.Entities.Users.User User = await GetUserByIdAsync(Id);

                if (User == null)
                {
                    #region (User Is Null)
                    return ActiveUserResult.UserNotFound;
                    #endregion
                }

                User.Active = true;
                User.Modified = true;

                await Context.SaveChangesAsync();

                return ActiveUserResult.Success;
            }
            catch (Exception Exception)
            {
                #region (Run Time Error)
                Log.AddError(Exception.Message);

                return ActiveUserResult.Error;
                #endregion
            }
        }
        #endregion

        #region (Deactive User)
        public async Task<DeactiveUserResult> DeactiveUserAsync(int Id)
        {
            try
            {
                DataLayer.Entities.Users.User User = await GetUserByIdAsync(Id);

                if (User == null)
                {
                    #region (User Is Null)
                    return DeactiveUserResult.UserNotFound;
                    #endregion
                }

                User.Active = false;
                User.Modified = true;
                User.ModifiedBy = "ADMIN";

                await Context.SaveChangesAsync();

                return DeactiveUserResult.Success;
            }
            catch (Exception Exception)
            {
                #region (Run Time Error)
                Log.AddError(Exception.Message);

                return DeactiveUserResult.Error;
                #endregion
            }
        }
        #endregion

        #region (Permission)
        #region (Get Permission)
        public async Task<List<DataLayer.Entities.Users.Permission>> GetUserPermissionsAsync(int Id)
        {
            try
            {
                DataLayer.Entities.Users.User User = await Context.Users.Include(U => U.UserPermissions).Where(U => U.Id == Id).SingleOrDefaultAsync();

                return User.UserPermissions.Select(UP => UP.Permission).ToList();
            }
            catch (Exception Exception)
            {
                #region (Run Time Error)
                Log.AddError(Exception.Message);

                return null;
                #endregion
            }
        }
        #endregion
        #endregion

        #region (Addresses)
        #region (Get List)
        public List<DataLayer.Entities.Users.Address> GetUserAddressesByUserIdSync(int Id)
        {
            try
            {
                List<DataLayer.Entities.Users.Address> Address = Context.Addresses.Where(A => A.UserId == Id).ToList();

                return Address;
            }
            catch (Exception Exception)
            {
                #region (Run Time Error)
                Log.AddError(Exception.Message);

                return null;
                #endregion
            }
        }
        #endregion

        #region (Get)
        public DataLayer.Entities.Users.Address GetUserAddressByIdSync(int Id)
        {
            try
            {
                DataLayer.Entities.Users.Address Address = Context.Addresses.Where(A => A.Id == Id).SingleOrDefault();

                return Address;
            }
            catch (Exception Exception)
            {
                #region (Run Time Error)
                Log.AddError(Exception.Message);

                return null;
                #endregion
            }
        }

        public DataLayer.Entities.Users.Address GetFitsrUserAddressByuserId(int Id)
        {
            try
            {
                DataLayer.Entities.Users.Address Address = Context.Addresses.FirstOrDefault(A => A.UserId == Id);

                return Address;
            }
            catch (Exception Exception)
            {
                #region (Run Time Error)
                Log.AddError(Exception.Message);

                return null;
                #endregion
            }
        }
        #endregion

        #region (Add)
        public async Task<AddUserAddressResult> AddUserAddressesAsync(AddUserAddressViewModel AddUserAddressViewModel)
        {
            try
            {
                DataLayer.Entities.Users.User User = await GetUserByIdAsync(AddUserAddressViewModel.UserId);

                if (User == null)
                {
                    #region	(User Is Null)
                    return AddUserAddressResult.Error;
                    #endregion
                }

                List<DataLayer.Entities.Users.Address> Addresses = Context.Addresses.Where(A => A.UserId == User.Id && A.Active).ToList();

                if (Addresses.Count > 0 && Addresses != null)
                {
                    #region (Deactive All Addresses)
                    for (int Index = 0; Index < Addresses.Count; Index++)
                    {
                        Addresses[Index].Active = false;
                    }
                    #endregion
                }

                DataLayer.Entities.Users.Address Address = new DataLayer.Entities.Users.Address();

                Address.Shire = AddUserAddressViewModel.Shire.SanitizeText();
                Address.City = AddUserAddressViewModel.City.SanitizeText();
                Address.Detail = AddUserAddressViewModel.Detail.SanitizeText();
                Address.Mobile = AddUserAddressViewModel.Mobile.SanitizeText();
                Address.PostalCode = AddUserAddressViewModel.PostalCode.SanitizeText();

                Address.Active = true;

                Address.UserId = User.Id;

                Address.CreatedDate = DateTime.Now;
                Address.CreatedBy = "ADMIN";

                Context.Addresses.Add(Address);

                await Context.SaveChangesAsync();

                return AddUserAddressResult.Success;
            }
            catch (Exception Exception)
            {
                #region (Run Time Error)
                Log.AddError(Exception.Message);

                return AddUserAddressResult.Error;
                #endregion
            }
        }
        #endregion

        #region (Edit)
        public async Task<EditUserAddressResult> EditUserAddressesAsync(EditUserAddressViewModel EditUserAddressViewModel)
        {
            try
            {
                DataLayer.Entities.Users.User User = await GetUserByIdAsync(EditUserAddressViewModel.UserId);

                if (User == null)
                {
                    #region	(User Is Null)
                    return EditUserAddressResult.Error;
                    #endregion
                }

                DataLayer.Entities.Users.Address Address = GetFitsrUserAddressByuserId(User.Id);

                if (Address == null)
                {
                    #region	(Address Is Null)
                    return EditUserAddressResult.Error;
                    #endregion
                }

                Address.Shire = EditUserAddressViewModel.Shire;
                Address.City = EditUserAddressViewModel.City;
                Address.Detail = EditUserAddressViewModel.Detail;
                Address.Mobile = EditUserAddressViewModel.Mobile;
                Address.PostalCode = EditUserAddressViewModel.PostalCode;

                Address.Modified = true;
                Address.ModifiedBy = "ADMIN";

                Context.Addresses.Update(Address);

                await Context.SaveChangesAsync();

                return EditUserAddressResult.Success;
            }
            catch (Exception Exception)
            {
                #region (Run Time Error)
                Log.AddError(Exception.Message);

                return EditUserAddressResult.Error;
                #endregion
            }
        }
        #endregion

        #region (Active)
        public async Task<ActiveUserAddressResult> ActiveUserAddressAsync(int Id)
        {
            try
            {
                DataLayer.Entities.Users.Address Address = GetUserAddressByIdSync(Id);

                if (Address == null)
                {
                    #region (Address Is Null)
                    return ActiveUserAddressResult.Error;
                    #endregion
                }

                Address.Active = true;
                Address.Modified = true;

                await Context.SaveChangesAsync();

                return ActiveUserAddressResult.Success;
            }
            catch (Exception Exception)
            {
                #region (Run Time Error)
                Log.AddError(Exception.Message);

                return ActiveUserAddressResult.Error;
                #endregion
            }
        }
        #endregion

        #region (Deactive)
        public async Task<DeactiveUserAddressResult> DeactiveUserAddressAsync(int Id)
        {
            try
            {
                DataLayer.Entities.Users.Address Address = GetUserAddressByIdSync(Id);

                if (Address == null)
                {
                    #region (Address Is Null)
                    return DeactiveUserAddressResult.Error;
                    #endregion
                }

                Address.Active = false;
                Address.Modified = true;

                await Context.SaveChangesAsync();

                return DeactiveUserAddressResult.Success;
            }
            catch (Exception Exception)
            {
                #region (Run Time Error)
                Log.AddError(Exception.Message);

                return DeactiveUserAddressResult.Error;
                #endregion
            }
        }
        #endregion

        #region (Delete)
        public async Task<DeleteUserAddressResult> DeleteUserAddressAsync(int Id)
        {
            try
            {
                DataLayer.Entities.Users.Address Address = GetUserAddressByIdSync(Id);

                if (Address == null)
                {
                    #region (Address Is Null)
                    return DeleteUserAddressResult.Error;
                    #endregion
                }

                Context.Addresses.Remove(Address);

                await Context.SaveChangesAsync();

                return DeleteUserAddressResult.Success;
            }
            catch (Exception Exception)
            {
                #region (Run Time Error)
                Log.AddError(Exception.Message);

                return DeleteUserAddressResult.Error;
                #endregion
            }
        }
        #endregion
        #endregion

        #region (Account Panel)
        #region (Complete Account Information)
        public async Task<AccountInformationResult> CompleteAccountInformationAsync(AccountInformationViewModel AccountInformationViewModel)
        {
            try
            {
                DataLayer.Entities.Users.User User = await GetUserByUserNameAsync(AccountInformationViewModel.UserName);

                if (User == null)
                {
                    return AccountInformationResult.Error;
                }

                DataLayer.Entities.Users.User UserByEmail = await GetUserByEmailAsync(AccountInformationViewModel.Email);

                if (UserByEmail != null && UserByEmail.Id != User.Id)
                {
                    #region (Email Exist)
                    return AccountInformationResult.EmailExist;
                    #endregion
                }

                DataLayer.Entities.Users.User UserByMobile = await GetUserByMobileAsync(AccountInformationViewModel.Mobile);

                if (UserByMobile != null && UserByMobile.Id != User.Id)
                {
                    #region	(Mobile Exist)
                    return AccountInformationResult.MobileExist;
                    #endregion
                }

                User.Name = AccountInformationViewModel.Name.SanitizeText();
                User.Family = AccountInformationViewModel.Family.SanitizeText();
                User.Email = AccountInformationViewModel.Email.SanitizeText();
                User.Mobile = AccountInformationViewModel.Mobile;

                User.Modified = true;
                User.ModifiedBy = "User";

                await Context.SaveChangesAsync();

                return AccountInformationResult.Success;
            }
            catch (Exception Exception)
            {
                #region (Run Time Error)
                Log.AddError(Exception.Message);

                return AccountInformationResult.Error;
                #endregion
            }
        }
        #endregion

        #region (Get User Addresses By User Name Sync)
        public List<DataLayer.Entities.Users.Address> GetUserAddressesByUserNameSync(string UserName)
        {
            try
            {
                DataLayer.Entities.Users.User User = GetUserByUserNameSync(UserName);

                List<DataLayer.Entities.Users.Address> Addresses = Context.Addresses
                    .Where(A => A.UserId == User.Id && A.Active)
                    .ToList();

                return Addresses;
            }
            catch (Exception Exception)
            {
                #region (Run Time Error)
                Log.AddError(Exception.Message);

                return null;
                #endregion
            }
        }
        #endregion
        #endregion

        #region (Change Password)
        public async Task<ChangePasswordResult> ChangePasswordAsync(ChangePasswordViewModel ChangePasswordViewModel)
        {
            try
            {
                string OldPassword = Hash.EncodeToMd5(ChangePasswordViewModel.OldPassword);

                DataLayer.Entities.Users.User User = await GetUserByUserNameAsync(ChangePasswordViewModel.UserName);

                if (User == null)
                {
                    return ChangePasswordResult.Error;
                }

                if (User.Password != OldPassword)
                {
                    return ChangePasswordResult.WrongPassword;
                }

                #region (Update New Password)
                string NewPassword = Hash.EncodeToMd5(ChangePasswordViewModel.NewPassword);

                User.Password = NewPassword;

                Context.Update(User);

                await Context.SaveChangesAsync();
                #endregion

                return ChangePasswordResult.Success;
            }
            catch (Exception Exception)
            {
                #region (Run Time Error)
                Log.AddError(Exception.Message);

                return ChangePasswordResult.Error;
                #endregion
            }
        }
        #endregion
    }
}
