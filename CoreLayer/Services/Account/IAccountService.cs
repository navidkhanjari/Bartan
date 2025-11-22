using CoreLayer.ViewModels.Account;
using CoreLayer.ViewModels.Account.Address;
using CoreLayer.ViewModels.Filter;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CoreLayer.Services.Account
{
	public interface IAccountService
	{
		Task<RegisterUserResult> Register(RegisterViewModel RegisterViewModel);
		Task<LoginUserResult> Login(LoginViewModel LoginViewModel);
		Task<ForgotPasswordResult> ForgotPasswordAsync(ForgotPasswordViewModel ForgotPasswordViewModel);

		Task<DataLayer.Entities.Users.User> GetUserByMobileAsync(string Mobile);
		Task<DataLayer.Entities.Users.User> GetUserByEmailAsync(string Email);
		Task<DataLayer.Entities.Users.User> GetUserByUserNameAsync(string UserName);
		DataLayer.Entities.Users.User GetUserByUserNameSync(string UserName);
		Task<DataLayer.Entities.Users.User> GetUserByIdAsync(int Id);
		Task<DataLayer.Entities.Users.User> GetUserDatailAsync(int Id);
		DataLayer.Entities.Users.User GetUserByIdSync(int Id);
		UserFilterViewModel GetUsersByFilter(UserFilterViewModel UserFilterViewModel);
		Task<List<DataLayer.Entities.Users.Permission>> GetUserPermissionsAsync(int Id);

		Task<AddUserResult> AddUserAsync(AddUserViewModel AddUserViewModel);
		Task<EditUserResult> EditUserAsync(EditUserViewModel EditUserViewModel);
		Task<RemoveUserResult> RemoveUserAsync(int Id);
		Task<DeleteUserResult> DeleteUserAsync(int Id);
		Task<RestoreUserResult> RestoreUserAsync(int Id);
		Task<ActiveUserResult> ActiveUserAsync(int Id);
		Task<DeactiveUserResult> DeactiveUserAsync(int Id);

		List<DataLayer.Entities.Users.Address> GetUserAddressesByUserIdSync(int Id);
		DataLayer.Entities.Users.Address GetUserAddressByIdSync(int Id);
		Task<AddUserAddressResult> AddUserAddressesAsync(AddUserAddressViewModel AddUserAddressViewModel);
		Task<EditUserAddressResult> EditUserAddressesAsync(EditUserAddressViewModel EditUserAddressViewModel);
		Task<ActiveUserAddressResult> ActiveUserAddressAsync(int Id);
		Task<DeactiveUserAddressResult> DeactiveUserAddressAsync(int Id);
		Task<DeleteUserAddressResult> DeleteUserAddressAsync(int Id);

		Task<AccountInformationResult> CompleteAccountInformationAsync(AccountInformationViewModel AccountInformationViewModel);
		List<DataLayer.Entities.Users.Address> GetUserAddressesByUserNameSync(string UserName);
		Task<ChangePasswordResult> ChangePasswordAsync(ChangePasswordViewModel ChangePasswordViewModel);
	}
}
