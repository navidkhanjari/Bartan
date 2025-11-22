using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using CoreLayer.Utilities.Security;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace UI.Areas.Account.Controllers
{
	public class AccountController : BaseController
	{
		#region (Fields)
		readonly string Merchant = "1a5fab6b-0d9a-4c3b-adde-7eb8f2a27531";
		string Authority;
		#endregion

		#region (Dependency Injection)
		private readonly CoreLayer.Services.Account.IAccountService IAccountService;
		private readonly CoreLayer.Services.Orders.IOrderService IOrderService;
		private readonly CoreLayer.Services.Discount.IDiscountService IDiscountService;
		public AccountController(CoreLayer.Services.Account.IAccountService IAccountService, CoreLayer.Services.Orders.IOrderService IOrderService, CoreLayer.Services.Discount.IDiscountService IDiscountService)
		{
			this.IAccountService = IAccountService;
			this.IOrderService = IOrderService;
			this.IDiscountService = IDiscountService;
		}
		#endregion

		#region (Index)
		[HttpGet("account")]
		[HttpGet("account/index")]
		public IActionResult Index()
		{
			DataLayer.Entities.Users.User UserInfo = IAccountService.GetUserByUserNameSync(User.Identity.Name);

			if (UserInfo == null)
			{
				return NotFound();
			}

			if (string.IsNullOrEmpty(UserInfo.Name) || string.IsNullOrEmpty(UserInfo.Family) || string.IsNullOrEmpty(UserInfo.Email))
			{
				#region (User Info Is Not Complete)
				return RedirectToAction("Information");
				#endregion
			}

			CoreLayer.ViewModels.Account.AccountInformationViewModel AccountInformationViewModel = CoreLayer.Mappers.Users.UserMapper.UserMapToAccountInformation(UserInfo);

			return View(AccountInformationViewModel);
		}
		#endregion

		#region (Information)
		#region (Get)
		[HttpGet("account/information")]
		public IActionResult Information()
		{
			DataLayer.Entities.Users.User UserInfo = IAccountService.GetUserByUserNameSync(User.Identity.Name);

			if (UserInfo == null)
			{
				return NotFound();
			}

			CoreLayer.ViewModels.Account.AccountInformationViewModel AccountInformationViewModel = CoreLayer.Mappers.Users.UserMapper.UserMapToAccountInformation(UserInfo);

			if (string.IsNullOrEmpty(AccountInformationViewModel.Name) || string.IsNullOrEmpty(AccountInformationViewModel.Family) || string.IsNullOrEmpty(AccountInformationViewModel.Email))
			{
				ViewBag.CompleteInfo = false;
			}

			return View(AccountInformationViewModel);
		}
		#endregion

		#region (Post)
		[HttpPost("account/information")]
		public async Task<IActionResult> Information(CoreLayer.ViewModels.Account.AccountInformationViewModel AccountInformationViewModel)
		{
			if (!ModelState.IsValid)
			{
				#region (Client Side Error)
				return View(AccountInformationViewModel);
				#endregion
			}

			CoreLayer.ViewModels.Account.AccountInformationResult Result = await IAccountService.CompleteAccountInformationAsync(AccountInformationViewModel);

			switch (Result)
			{
				#region (Complete Account Information)
				case CoreLayer.ViewModels.Account.AccountInformationResult.Error:
					ErrorAlert("ثبت جزئیات با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Account.AccountInformationResult.EmailExist:
					ErrorAlert("ایمیل وارد شده تکراری می باشد!");
					break;
				case CoreLayer.ViewModels.Account.AccountInformationResult.MobileExist:
					ErrorAlert("شماره موبایل وارد شده تکراری می باشد");
					break;
				case CoreLayer.ViewModels.Account.AccountInformationResult.Success:
					SuccessAlert("ثبت جزئیات با موفقیت انجام شد.");

					return RedirectToAction("Index");
					#endregion
			}

			return View(AccountInformationViewModel);
		}
		#endregion
		#endregion

		#region (Addresses)
		#region (Get)
		[HttpGet("/account/addresses")]
		public IActionResult Addresses()
		{
			List<DataLayer.Entities.Users.Address> Addresses = IAccountService.GetUserAddressesByUserNameSync(User.Identity.Name);

			List<CoreLayer.ViewModels.Account.Address.UserAddressesForShowViewModel> UserAddressesForShowViewModels = CoreLayer.Mappers.Users.UserMapper.UserAddressesMapToUserAddressesForShowViewModel(Addresses);

			return View(UserAddressesForShowViewModels);
		}
		#endregion
		#endregion

		#region (Add Address)
		#region (Post)
		[HttpPost("/account/addAddress")]
		public async Task<IActionResult> AddAddress(CoreLayer.ViewModels.Account.Address.AddUserAddressViewModel AddUserAddressViewModel)
		{
			DataLayer.Entities.Users.User CurrentUser = await IAccountService.GetUserByUserNameAsync(User.Identity.Name);

			AddUserAddressViewModel.UserId = CurrentUser.Id;

			CoreLayer.ViewModels.Account.Address.AddUserAddressResult Result = await IAccountService.AddUserAddressesAsync(AddUserAddressViewModel);

			switch (Result)
			{
				#region (Add Address Result)
				case CoreLayer.ViewModels.Account.Address.AddUserAddressResult.Error:
					ErrorAlert("افزودن آدرس با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Account.Address.AddUserAddressResult.Success:
					SuccessAlert("افزودن آدرس با موفقیت انجام شد!");
					break;
					#endregion
			}

			if (AddUserAddressViewModel.FromCheckouts)
			{
				return RedirectToAction("Checkouts", "Account", new { AddUserAddressViewModel.OrderId });
			}
			else
			{
				return RedirectToAction("Addresses");
			}
		}
        #endregion
        #endregion

        #region (Edit Address)
        #region (Post)
        [HttpPost("/account/editAddress")]
        public async Task<IActionResult> EditAddress(CoreLayer.ViewModels.Account.Address.EditUserAddressViewModel editUserAddressViewModel)
        {
            DataLayer.Entities.Users.User currentUser = await IAccountService.GetUserByUserNameAsync(User.Identity.Name);

            editUserAddressViewModel.UserId = currentUser.Id;

            CoreLayer.ViewModels.Account.Address.EditUserAddressResult result = await IAccountService.EditUserAddressesAsync(editUserAddressViewModel);

            switch (result)
            {
                #region (Add Address Result)
                case CoreLayer.ViewModels.Account.Address.EditUserAddressResult.Error:
                    ErrorAlert("ویرایش آدرس با خطا مواجه شد!");
                    break;
                case CoreLayer.ViewModels.Account.Address.EditUserAddressResult.Success:
                    SuccessAlert("ویرایش آدرس با موفقیت انجام شد!");
                    break;
                    #endregion
            }

            if (editUserAddressViewModel.FromCheckouts)
            {
                return RedirectToAction("Checkouts", "Account", new { editUserAddressViewModel.OrderId });
            }
            else
            {
                return RedirectToAction("Addresses");
            }
        }
        #endregion
        #endregion

        #region (Change Password)
        #region (Get)
        [HttpGet("/account/changepassword")]
		public IActionResult ChangePassword()
		{
			return View();
		}
		#endregion

		#region (Post)
		[HttpPost("account/changepassword")]
		public async Task<IActionResult> ChangePassword(CoreLayer.ViewModels.Account.ChangePasswordViewModel ChangePasswordViewModel)
		{
			if (!ModelState.IsValid)
			{
				#region (Client Side Error)
				return View(ChangePasswordViewModel);
				#endregion
			}

			ChangePasswordViewModel.UserName = User.Identity.Name;

			CoreLayer.ViewModels.Account.ChangePasswordResult Result = await IAccountService.ChangePasswordAsync(ChangePasswordViewModel);

			switch (Result)
			{
				#region (Complete Account Information)
				case CoreLayer.ViewModels.Account.ChangePasswordResult.Error:
					ErrorAlert("تغییر کلمه عبور با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Account.ChangePasswordResult.WrongPassword:
					ErrorAlert("کلمه عبور فعلی اشتباه وارد شده است!");
					break;
				case CoreLayer.ViewModels.Account.ChangePasswordResult.Success:
					SuccessAlert("تغییر کلمه عبور با موفقیت انجام شد.");
					return RedirectToAction("Index");
					#endregion
			}

			return View(ChangePasswordViewModel);
		}
		#endregion
		#endregion

		#region (Orders)
		#region (Get)
		[HttpGet("account/orders")]
		public async Task<IActionResult> Orders()
		{
			List<DataLayer.Entities.Orders.Order> Orders = await IOrderService.GetOrdersListByUserNameAsync(User.Identity.Name);

			List<CoreLayer.ViewModels.Account.Orders.OrdersListForShowViewModel> OrdersListForShowViewModel = CoreLayer.Mappers.Orders.OrdersMapper.UserOrdersMapToOrdersListForShowViewModel(Orders);

			return View(OrdersListForShowViewModel);
		}
		#endregion
		#endregion

		#region (Order Details)
		#region (Get)
		[HttpGet("account/order/{OrderId:int}")]
		public async Task<IActionResult> OrderDetails(int OrderId)
		{
			List<DataLayer.Entities.Orders.OrderDetail> OrderDetails = await IOrderService.GetOrderDetailsByOrderIdAsync(OrderId);

			List<CoreLayer.ViewModels.Account.Orders.OrderDetailsListForShowViewModel> OrderDetailsListForShowViewModel = CoreLayer.Mappers.Orders.OrdersMapper.OrderDetailsMapToOrderDetailsListForShowViewModel(OrderDetails);

			return View(OrderDetailsListForShowViewModel);
		}
		#endregion
		#endregion

		#region (Check Outs)
		#region (Get)
		[HttpGet("checkouts")]
		public IActionResult Checkouts()
		{
			CoreLayer.ViewModels.Orders.CheckoutsDetailViewModel CheckoutsDetailViewModel = IOrderService.GetCheckoutsDetailViewModelSync(User.Identity.Name);

			return View(CheckoutsDetailViewModel);
		}
		#endregion

		#region (Post)
		[HttpPost("checkouts")]
		public async Task<IActionResult> Checkouts(CoreLayer.ViewModels.Orders.CheckoutsDetailViewModel CheckoutsDetailViewModel)
		{
			string UserName = User.Identity.Name;

			DataLayer.Entities.Orders.Order Order = await IOrderService.GetOrderByIdAsync(CheckoutsDetailViewModel.OrderId);

			if (Order == null && Order != null && Order.User.UserName != UserName)
			{
				ErrorAlert("خطایی رخ داد!");

				return NotFound();
			}

			if (CheckoutsDetailViewModel.Description?.Length < 500)
			{
				Order.Description = CheckoutsDetailViewModel.Description.SanitizeText();

				IOrderService.UpdateOrderSync(Order.Id);
			}

			#region Online Payment
			try
			{
				string Callbackurl = $"https://nakstore.ir/OnlinePayment/{Order.Id}";

				string requesturl;
				requesturl = "https://api.zarinpal.com/pg/v4/payment/request.json?merchant_id=" +
					Merchant + "&amount=" + Order.Sum * 10 +
					"&callback_url=" + Callbackurl +
					"&description=" + "خرید کالا - ناک استور";

				var client = new RestClient(requesturl);

				client.Timeout = -1;

				var request = new RestRequest(Method.POST);

				request.AddHeader("accept", "application/json");

				request.AddHeader("content-type", "application/json");

				IRestResponse requestresponse = client.Execute(request);

				Newtonsoft.Json.Linq.JObject jo = Newtonsoft.Json.Linq.JObject.Parse(requestresponse.Content);
				string errorscode = jo["errors"].ToString();

				Newtonsoft.Json.Linq.JObject jodata = Newtonsoft.Json.Linq.JObject.Parse(requestresponse.Content);
				string dataauth = jodata["data"].ToString();


				if (dataauth != "[]")
				{
					Authority = jodata["data"]["authority"].ToString();
					string gatewayUrl = "https://www.zarinpal.com/pg/StartPay/" + Authority;
					return Redirect(gatewayUrl);
				}
				else
				{
					return BadRequest("error " + errorscode);
				}
			}

			catch (Exception Exception)
			{
				CoreLayer.Software.Log.AddError(Exception.Message);
			}
			#endregion

			return View();
		}
		#endregion
		#endregion

		#region (Apply Discount Code)
		[HttpPost("checkouts/applyDiscountCode")]
		public async Task<IActionResult> ApplyDiscountCode(CoreLayer.ViewModels.Discount.ApplyDiscountCodeViewModel ApplyDiscountCodeViewModel)
		{
			CoreLayer.ViewModels.Discount.ApplyDiscountCodeResult Result = await IDiscountService.ApplyDiscountCodeAsync(ApplyDiscountCodeViewModel);

			switch (Result)
			{
				case CoreLayer.ViewModels.Discount.ApplyDiscountCodeResult.Success:
					SuccessAlert("کد تخفیف با موفقیت ثبت شد.");
					break;
				case CoreLayer.ViewModels.Discount.ApplyDiscountCodeResult.Error:
					ErrorAlert("خطایی در ثبت کد تخفیف رخ داد!");
					break;
				case CoreLayer.ViewModels.Discount.ApplyDiscountCodeResult.NotExist:
					ErrorAlert("کد تخفیف وارد شده اشتباه است!");
					break;
				case CoreLayer.ViewModels.Discount.ApplyDiscountCodeResult.UsedByCurrentUser:
					InfoAlert("شما قبلا از کد تخفیف مورد نظر استفاده کرده اید!");
					break;
				case CoreLayer.ViewModels.Discount.ApplyDiscountCodeResult.FinishUsableCount:
					InfoAlert("تعداد مجاز استفاده از کد تخفیف به پایان رسیده است!");
					break;
				case CoreLayer.ViewModels.Discount.ApplyDiscountCodeResult.UsageDateHasNotStarted:
					InfoAlert("زمان استفاده از کد تخفیف شروع نشده است!");
					break;
				case CoreLayer.ViewModels.Discount.ApplyDiscountCodeResult.UsageDateFinished:
					InfoAlert("زمان استفاده از کد تخفیف به پایان رسیده است!");
					break;
				case CoreLayer.ViewModels.Discount.ApplyDiscountCodeResult.MinimumPriceError:
					InfoAlert("سفارش شما به حداقل میزان خود برای استفاده از کد تخفیف مورد نظر نرسیده است!");
					break;
				case CoreLayer.ViewModels.Discount.ApplyDiscountCodeResult.UseDiscountBefore:
					InfoAlert("امکان استفاده بیشتر از یک کد تخفیف وجود ندارد!");
					break;
			}

			return RedirectToAction("Checkouts");
		}
		#endregion

		#region (Log Out)
		[HttpPost("account/logout")]
		[Route("/account/logout")]
		public async Task<IActionResult> Logout()
		{
			await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

			return Redirect("/");
		}
		#endregion
	}
}
