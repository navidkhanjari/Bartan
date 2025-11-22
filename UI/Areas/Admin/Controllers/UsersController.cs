using Microsoft.AspNetCore.Mvc;
using Rotativa.AspNetCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace UI.Areas.Admin.Controllers
{
	public class UsersController : BaseController
	{
		#region (Dependency Injection)
		private readonly CoreLayer.Services.Account.IAccountService IAccountService;
		public UsersController(CoreLayer.Services.Account.IAccountService IAccountService)
		{
			this.IAccountService = IAccountService;
		}
		#endregion

		#region (Index)
		#region (Get)
		[HttpGet("Admin/Users")]
		public IActionResult Index(CoreLayer.ViewModels.Filter.UserFilterViewModel UserFilterViewModel)
		{
			return View(IAccountService.GetUsersByFilter(UserFilterViewModel));
		}
		#endregion
		#endregion

		#region (Add)
		#region (Get)
		[HttpGet("Admin/Users/Add")]
		public IActionResult AddUser()
		{
			return View();
		}
		#endregion

		#region (Post)
		[HttpPost("Admin/Users/Add")]
		public async Task<IActionResult> AddUser(CoreLayer.ViewModels.Account.AddUserViewModel AddUserViewModel)
		{
			if (!ModelState.IsValid)
			{
				#region (Client Side Error)
				return View(AddUserViewModel);
				#endregion
			}

			CoreLayer.ViewModels.Account.AddUserResult Result = await IAccountService.AddUserAsync(AddUserViewModel);

			switch (Result)
			{
				#region (Add User Result)
				case CoreLayer.ViewModels.Account.AddUserResult.Error:
					ErrorAlert("ثبت کاربر با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Account.AddUserResult.UserNameExist:
					ErrorAlert("نام کاربری تکراری است!");
					break;
				case CoreLayer.ViewModels.Account.AddUserResult.MobileExist:
					ErrorAlert("موبایل تکراری است!");
					break;
				case CoreLayer.ViewModels.Account.AddUserResult.EmailExist:
					ErrorAlert("ایمیل تکراری است!");
					break;
				case CoreLayer.ViewModels.Account.AddUserResult.Success:
					SuccessAlert("ثبت کاربر با موفقیت انجام شد.");

					return RedirectToAction("Index");
					#endregion
			}

			return View(AddUserViewModel);
		}
		#endregion
		#endregion

		#region (Edit)
		#region (Get)
		[HttpGet("Admin/Users/Edit/{Id}")]
		public IActionResult EditUser(int Id)
		{
			DataLayer.Entities.Users.User User = IAccountService.GetUserByIdSync(Id);

			#region (User Not Found)
			if (User == null)
			{
				return NotFound();
			}
			#endregion

			CoreLayer.ViewModels.Account.EditUserViewModel EditUserViewModel = CoreLayer.Mappers.Users.UserMapper.UserMapToEditUserViewModel(User);

			return View(EditUserViewModel);
		}
		#endregion

		#region (Post)
		[HttpPost("Admin/Users/Edit/{Id}")]
		public async Task<IActionResult> EditUser(CoreLayer.ViewModels.Account.EditUserViewModel EditUserViewModel)
		{
			if (!ModelState.IsValid)
			{
				#region (Client Side Error)
				return View(EditUserViewModel);
				#endregion
			}

			CoreLayer.ViewModels.Account.EditUserResult Result = await IAccountService.EditUserAsync(EditUserViewModel);

			switch (Result)
			{
				#region (Edit User Result)
				case CoreLayer.ViewModels.Account.EditUserResult.Error:
					ErrorAlert("ویرایش کاربر با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Account.EditUserResult.UserNameExist:
					ErrorAlert("نام کاربری تکراری است!");
					break;
				case CoreLayer.ViewModels.Account.EditUserResult.MobileExist:
					ErrorAlert("موبایل تکراری است!");
					break;
				case CoreLayer.ViewModels.Account.EditUserResult.EmailExist:
					ErrorAlert("ایمیل تکراری است!");
					break;
				case CoreLayer.ViewModels.Account.EditUserResult.Success:
					SuccessAlert("ویرایش کاربر با موفقیت انجام شد.");

					return RedirectToAction("Index");
					#endregion
			}

			return View(EditUserViewModel);
		}
		#endregion
		#endregion

		#region (Remove)
		#region (Post)
		[HttpPost("Admin/Users/Remove/{Id}")]
		public async Task<IActionResult> RemoveUser(int Id)
		{
			CoreLayer.ViewModels.Account.RemoveUserResult Result = await IAccountService.RemoveUserAsync(Id);

			switch (Result)
			{
				#region (Remove Result)
				case CoreLayer.ViewModels.Account.RemoveUserResult.UserNotFound:
					ErrorAlert("کاربری یافت نشد!");
					break;
				case CoreLayer.ViewModels.Account.RemoveUserResult.Error:
					ErrorAlert("حذف کاربر با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Account.RemoveUserResult.Success:
					SuccessAlert("حذف کاربر با موفقیت انجام شد.");

					return RedirectToAction("DetailUser", new { Id });
					#endregion
			}

			return RedirectToAction("Index");
		}
		#endregion
		#endregion

		#region (Delete)
		#region (Post)
		[HttpPost("Admin/Users/Delete/{Id}")]
		public async Task<IActionResult> DeleteUser(int Id)
		{
			CoreLayer.ViewModels.Account.DeleteUserResult Result = await IAccountService.DeleteUserAsync(Id);

			switch (Result)
			{
				#region (Result)
				case CoreLayer.ViewModels.Account.DeleteUserResult.UserNotFound:
					ErrorAlert("کاربری یافت نشد!");
					break;
				case CoreLayer.ViewModels.Account.DeleteUserResult.Error:
					ErrorAlert("حذف کاربر با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Account.DeleteUserResult.Success:
					SuccessAlert("حذف کاربر با موفقیت انجام شد.");
					break;
					#endregion
			}

			return RedirectToAction("Index");
		}
		#endregion
		#endregion

		#region (Restore)
		#region (Post)
		[HttpPost("Admin/Users/Restore/{Id}")]
		public async Task<IActionResult> RestoreUser(int Id)
		{
			CoreLayer.ViewModels.Account.RestoreUserResult Result = await IAccountService.RestoreUserAsync(Id);

			switch (Result)
			{
				#region (Restore Result)
				case CoreLayer.ViewModels.Account.RestoreUserResult.UserNotFound:
					ErrorAlert("کاربری یافت نشد!");
					break;
				case CoreLayer.ViewModels.Account.RestoreUserResult.Error:
					ErrorAlert("بازیابی کاربر با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Account.RestoreUserResult.Success:
					SuccessAlert("بازیابی کاربر با موفقیت انجام شد.");

					return RedirectToAction("DetailUser", new { Id });
					#endregion
			}

			return RedirectToAction("Index");
		}
		#endregion
		#endregion

		#region (Active)
		#region (Post)
		[HttpPost("Admin/Users/Active/{Id}")]
		public async Task<IActionResult> ActiveUser(int Id)
		{
			CoreLayer.ViewModels.Account.ActiveUserResult Result = await IAccountService.ActiveUserAsync(Id);

			switch (Result)
			{
				#region (Active Result)
				case CoreLayer.ViewModels.Account.ActiveUserResult.UserNotFound:
					ErrorAlert("کاربری یافت نشد!");
					break;
				case CoreLayer.ViewModels.Account.ActiveUserResult.Error:
					ErrorAlert("فعالسازی کاربر با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Account.ActiveUserResult.Success:
					SuccessAlert("فعالسازی کاربر با موفقیت انجام شد.");
					return RedirectToAction("DetailUser", new { Id });
					#endregion
			}

			return RedirectToAction("Index");
		}
		#endregion
		#endregion

		#region (Deactive)
		#region (Post)
		[HttpPost("Admin/Users/Deactive/{Id}")]
		public async Task<IActionResult> DeactiveUser(int Id)
		{
			CoreLayer.ViewModels.Account.DeactiveUserResult Result = await IAccountService.DeactiveUserAsync(Id);

			switch (Result)
			{
				#region (Deactive Result)
				case CoreLayer.ViewModels.Account.DeactiveUserResult.UserNotFound:
					ErrorAlert("کاربری یافت نشد!");
					break;
				case CoreLayer.ViewModels.Account.DeactiveUserResult.Error:
					ErrorAlert("مسدودسازی کاربر با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Account.DeactiveUserResult.Success:
					SuccessAlert("مسدودسازی کاربر با موفقیت انجام شد.");
					return RedirectToAction("DetailUser", new { Id });
					#endregion
			}

			return RedirectToAction("Index");
		}
		#endregion
		#endregion

		#region (Detail)
		#region (Get)
		[HttpGet("Admin/Users/Detail/{Id}")]
		public async Task<IActionResult> DetailUser(int Id)
		{
			DataLayer.Entities.Users.User User = await IAccountService.GetUserDatailAsync(Id);

			if (User == null)
			{
				return NotFound();
			}

			return View(User);
		}
		#endregion
		#endregion

		#region (Addresses)
		#region (Get)
		[HttpGet("Admin/Users/Addresses/{UserId}")]
		public IActionResult UserAddresses(int UserId)
		{
			List<DataLayer.Entities.Users.Address> Address = IAccountService.GetUserAddressesByUserIdSync(UserId);

			ViewBag.UserId = UserId;

			return View(Address);
		}
		#endregion

		#region (Add)
		#region (Get)
		[HttpGet("Admin/Users/Addresses/Add/{UserId}")]
		public IActionResult AddUserAddresses(int UserId)
		{
			ViewBag.UserId = UserId;

			return View();
		}
		#endregion

		#region (Post)
		[HttpPost("Admin/Users/Addresses/Add/{Id}")]
		public async Task<IActionResult> AddUserAddresses(CoreLayer.ViewModels.Account.Address.AddUserAddressViewModel AddUserAddressViewModel)
		{
			if (!ModelState.IsValid)
			{
				#region (Client Side Error)
				return View(AddUserAddressViewModel);
				#endregion
			}

			CoreLayer.ViewModels.Account.Address.AddUserAddressResult Result = await IAccountService.AddUserAddressesAsync(AddUserAddressViewModel);

			switch (Result)
			{
				#region (Add Address Result)
				case CoreLayer.ViewModels.Account.Address.AddUserAddressResult.Error:
					ErrorAlert("ثبت آدرس با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Account.Address.AddUserAddressResult.Success:
					SuccessAlert("ثبت آدرس با موفقیت انجام شد.");
					break;
					#endregion
			}

			return RedirectToAction("UserAddresses", new { AddUserAddressViewModel.UserId });
		}
		#endregion
		#endregion

		#region (Edit)
		#region (Get)
		[HttpGet("Admin/Users/Addresses/Edit/{UserId}/{AddressId}")]
		public IActionResult EditUserAddresses(int UserId, int AddressId)
		{
			DataLayer.Entities.Users.Address Address = IAccountService.GetUserAddressByIdSync(AddressId);

			if (Address == null)
			{
				return RedirectToAction("UserAddresses", new { UserId });
			}

			CoreLayer.ViewModels.Account.Address.EditUserAddressViewModel EditUserAddressViewModel = CoreLayer.Mappers.Users.UserMapper.AddressMapToEditUserViewModel(Address);

			return View(EditUserAddressViewModel);
		}
		#endregion

		#region (Post)
		[HttpPost("Admin/Users/Addresses/Edit/{UserId}/{AddressId}")]
		public async Task<IActionResult> EditUserAddresses(CoreLayer.ViewModels.Account.Address.EditUserAddressViewModel EditUserAddressViewModel)
		{
			if (!ModelState.IsValid)
			{
				#region (Client Side Error)
				return View(EditUserAddressViewModel);
				#endregion
			}

			CoreLayer.ViewModels.Account.Address.EditUserAddressResult Result = await IAccountService.EditUserAddressesAsync(EditUserAddressViewModel);

			switch (Result)
			{
				#region (Edit User Address Result)
				case CoreLayer.ViewModels.Account.Address.EditUserAddressResult.Error:
					ErrorAlert("ویرایش آدرس با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Account.Address.EditUserAddressResult.Success:
					SuccessAlert("ویرایش آدرس با موفقیت انجام شد.");
					break;
					#endregion
			}

			return RedirectToAction("UserAddresses", new { EditUserAddressViewModel.UserId });
		}
		#endregion
		#endregion

		#region (Active)
		[Route("Admin/Users/Addresses/Active/{UserId}/{AddressId}")]
		public async Task<IActionResult> ActiveAddress(int UserId, int AddressId)
		{
			CoreLayer.ViewModels.Account.Address.ActiveUserAddressResult Result = await IAccountService.ActiveUserAddressAsync(AddressId);

			switch (Result)
			{
				#region (Active User Address Result)
				case CoreLayer.ViewModels.Account.Address.ActiveUserAddressResult.Error:
					ErrorAlert("فعال سازی آدرس با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Account.Address.ActiveUserAddressResult.Success:
					SuccessAlert("فعال سازی آدرس با موفقیت انجام شد.");
					break;
					#endregion
			}

			return RedirectToAction("UserAddresses", new { UserId });
		}
		#endregion

		#region (Deactive)
		[Route("Admin/Users/Addresses/Deactive/{UserId}/{AddressId}")]
		public async Task<IActionResult> DeactiveAddress(int UserId, int AddressId)
		{
			CoreLayer.ViewModels.Account.Address.DeactiveUserAddressResult Result = await IAccountService.DeactiveUserAddressAsync(AddressId);

			switch (Result)
			{
				#region (Deactive User Address Result)
				case CoreLayer.ViewModels.Account.Address.DeactiveUserAddressResult.Error:
					ErrorAlert("غیرفعال سازی آدرس با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Account.Address.DeactiveUserAddressResult.Success:
					SuccessAlert("غیرفعال سازی آدرس با موفقیت انجام شد.");
					break;
					#endregion
			}

			return RedirectToAction("UserAddresses", new { UserId });
		}
		#endregion

		#region (Delete)
		[Route("Admin/Users/Addresses/Delete/{UserId}/{AddressId}")]
		public async Task<IActionResult> DeleteAddress(int UserId, int AddressId)
		{
			CoreLayer.ViewModels.Account.Address.DeleteUserAddressResult Result = await IAccountService.DeleteUserAddressAsync(AddressId);

			switch (Result)
			{
				#region (Delete User Address Result)
				case CoreLayer.ViewModels.Account.Address.DeleteUserAddressResult.Error:
					ErrorAlert("حذف آدرس با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Account.Address.DeleteUserAddressResult.Success:
					SuccessAlert("حذف آدرس با موفقیت انجام شد.");
					break;
					#endregion
			}

			return RedirectToAction("UserAddresses", new { UserId });
		}
		#endregion

		#region (User Address To PDF)
		[HttpGet("AddressPDF/{UserId}")]
		public IActionResult AddressPDF(int UserId)
		{
			DataLayer.Entities.Users.User User = IAccountService.GetUserByIdSync(UserId);

			DataLayer.Entities.Users.Address Address = IAccountService.GetUserAddressByIdSync(UserId);

			if (User == null || Address == null)
			{
				ErrorAlert("!لطفا مطمعن شوید کاربر آدرس فعال دارد سپس اقدام به چاپ نمایید");

				return RedirectToAction("Index", "Orders");
			}

			CoreLayer.ViewModels.Account.Address.AddressPdfViewModel AddressPdfViewModel = new CoreLayer.ViewModels.Account.Address.AddressPdfViewModel()
			{
				Name = $"{User.Name} {User.Family}",
				Address = $"{Address.Shire},{Address.City},{Address.Detail}",
				Mobile = Address.Mobile,
				PostalCode = Address.PostalCode
			};

			return new ViewAsPdf(AddressPdfViewModel, ViewData);
		}
		#endregion
		#endregion
	}
}
