using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using RestSharp;


namespace UI.Controllers
{
	public class AccountController : BaseController
	{
		#region (Field)
		public string ReturnUrl { get; set; }
		readonly string Merchant = "1a5fab6b-0d9a-4c3b-adde-7eb8f2a27531";
		#endregion

		#region (Dependency Injection)
		private readonly CoreLayer.Services.Account.IAccountService IAccountService;
		private readonly CoreLayer.Services.Orders.IOrderService IOrderService;
		private readonly CoreLayer.Utilities.Cookie.ICookieHelper ICookieHelper;
		private readonly CoreLayer.Utilities.Senders.ISmsSender ISmsSender;
		public AccountController(CoreLayer.Services.Account.IAccountService IAccountService,
			CoreLayer.Services.Orders.IOrderService IOrderService,
			CoreLayer.Utilities.Cookie.ICookieHelper ICookieHelper,
			CoreLayer.Utilities.Senders.ISmsSender ISmsSender)
		{
			this.IAccountService = IAccountService;
			this.IOrderService = IOrderService;
			this.ICookieHelper = ICookieHelper;
			this.ISmsSender = ISmsSender;
		}
		#endregion

	
		#region (Login)
		#region (Get)
		[HttpGet("login")]
		public IActionResult Login()
		{
			if (User.Identity.IsAuthenticated)
			{
				return Redirect("/");
			}

			return View();
		}
		#endregion

		#region (Post)
		[HttpPost("login"), ValidateAntiForgeryToken]
		public async Task<IActionResult> Login(CoreLayer.ViewModels.Account.LoginViewModel LoginViewModel, string ReturnUrl = null)
		{
			if (!ModelState.IsValid)
			{
				#region (Client Side Error)
				return View(LoginViewModel);
				#endregion
			}

			this.ReturnUrl = ReturnUrl;

			CoreLayer.ViewModels.Account.LoginUserResult Result = await IAccountService.Login(LoginViewModel);

			switch (Result)
			{
				#region (Login Result)
				case CoreLayer.ViewModels.Account.LoginUserResult.Error:
					ErrorAlert("ورود با خطا مواجه شد با پشتیبان سایت تماس بگیرید!");
					break;

				case CoreLayer.ViewModels.Account.LoginUserResult.UserRegisteredAndSmsSended:
                    InfoAlert("کد ورود برای شما ارسال شد");
                    ViewData["registerAndSendSmsCode"] = true;
                    break;
                case CoreLayer.ViewModels.Account.LoginUserResult.UserAlreadyRegisteredAndSmsSended:
					InfoAlert("کد ورود برای شما ارسال شد");
                    ViewData["registerAndSendSmsCode"] = true;
                    break;

                case CoreLayer.ViewModels.Account.LoginUserResult.SmsCodeIsOutDated:
                    ErrorAlert("کد وارد شده منقضی شده است");
                    ViewData["registerAndSendSmsCode"] = true;
                    ViewData["resendCode"] = true;
                    break;

                case CoreLayer.ViewModels.Account.LoginUserResult.SmsCodeIsWrong:
                    ErrorAlert("کد وارد شده اشتباه است");
                    ViewData["registerAndSendSmsCode"] = true;
                    ViewData["resendCode"] = true;
                    break;

                case CoreLayer.ViewModels.Account.LoginUserResult.UserNotActivated:
					InfoAlert("حساب کاربری شما مسدود شده است با پشتیبان سایت تماس بگیرید!");
					break;

				case CoreLayer.ViewModels.Account.LoginUserResult.Success:

					DataLayer.Entities.Users.User User = await IAccountService.GetUserByMobileAsync(LoginViewModel.Mobile);

					#region (Cookie)
					var Claims = new List<Claim>
						{
							new Claim(ClaimTypes.NameIdentifier,User.Id.ToString()),
							new Claim(ClaimTypes.MobilePhone,User.Mobile),
							new Claim(ClaimTypes.Name,User.UserName)
						};

					var Identity = new ClaimsIdentity(Claims, CookieAuthenticationDefaults.AuthenticationScheme);
					var Principal = new ClaimsPrincipal(Identity);
					var Properties = new AuthenticationProperties
					{
						IsPersistent = true
					};

					await HttpContext.SignInAsync(Principal, Properties);
					#endregion

					await SyncBasket(User.Id);

					SuccessAlert("ورود با موفقیت انجام شد!");

					if (!string.IsNullOrEmpty(this.ReturnUrl))
					{
						return Redirect(this.ReturnUrl);
					}

					return Redirect("/account");
					#endregion
			}

			return View(LoginViewModel);
		}
		#endregion
		#endregion

		#region (Forgot Password)
		#region (Get)
		[HttpGet("forgotPassword")]
		public IActionResult ForgotPassword()
		{
			if (User.Identity.IsAuthenticated)
			{
				return Redirect("/");
			}

			return View();
		}
		#endregion

		#region (Post)
		[HttpPost("forgotPassword"), ValidateAntiForgeryToken]
		public async Task<IActionResult> ForgotPassword(CoreLayer.ViewModels.Account.ForgotPasswordViewModel ForgotPasswordViewModel)
		{
			if (!ModelState.IsValid)
			{
				#region (Client Side Error)
				return View(ForgotPasswordViewModel);
				#endregion
			}

			CoreLayer.ViewModels.Account.ForgotPasswordResult Result = await IAccountService.ForgotPasswordAsync(ForgotPasswordViewModel);

			switch (Result)
			{
				#region (Forgot Password Result)
				case CoreLayer.ViewModels.Account.ForgotPasswordResult.NotExist:
					ErrorAlert("کاربری با مشخصات وارد شده یافت نشد!");
					break;
				case CoreLayer.ViewModels.Account.ForgotPasswordResult.EmailNotExist:
					InfoAlert("ایمیلی در حساب کاربری شما وجود ندارد، لطفا با پشتیبانی در ارتباط باشید.");
					break;
				case CoreLayer.ViewModels.Account.ForgotPasswordResult.Error:
					ErrorAlert("عملیات با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Account.ForgotPasswordResult.Success:
					SuccessAlert("کلمه عبور شما تغییر کرد و برای شما پیامک گردید.");
					return View(ForgotPasswordViewModel);
					#endregion
			}

			return View();
		}
		#endregion
		#endregion

	

		#region (Add Item To Basket)
		#region (Post)
		[HttpPost("/addItemToBasket")]
		public IActionResult AddItemToBasket(CoreLayer.ViewModels.Product.OrderDetails.ProductInfoViewModel ProductInfoViewModel)
		{
			if (User.Identity.IsAuthenticated)
			{
				#region (User Is Authenticated)
				CoreLayer.ViewModels.Orders.OrderDetails.AddItemToBasketResult Result = IOrderService.AddItemToBasketSync(User.Identity.Name, ProductInfoViewModel.Id, ProductInfoViewModel);

				switch (Result)
				{
					case CoreLayer.ViewModels.Orders.OrderDetails.AddItemToBasketResult.Success:
						SuccessAndShowBasket("محصول به سبد خرید افزوده شد.");
						break;
					case CoreLayer.ViewModels.Orders.OrderDetails.AddItemToBasketResult.Error:
						ErrorAlert("!با خطا مواجه شد");
						break;
					case CoreLayer.ViewModels.Orders.OrderDetails.AddItemToBasketResult.ProductCountUnavailable:
						InfoAlert("تعداد درخواستی از محصول موجود نمیباشد!");
						break;
				}
				#endregion
			}
			else
			{
				#region (User Is Not Authenticated)
				CoreLayer.ViewModels.Orders.OrderDetails.AddItemToBasketResult Result = ICookieHelper.AddItemToBasket(ProductInfoViewModel);

				switch (Result)
				{
					case CoreLayer.ViewModels.Orders.OrderDetails.AddItemToBasketResult.Success:
						SuccessAndShowBasket("محصول به سبد خرید افزوده شد.");
						break;
					case CoreLayer.ViewModels.Orders.OrderDetails.AddItemToBasketResult.Error:
						ErrorAlert("!با خطا مواجه شد");
						break;
					case CoreLayer.ViewModels.Orders.OrderDetails.AddItemToBasketResult.ProductCountUnavailable:
						InfoAlert("تعداد درخواستی از محصول موجود نمیباشد!");
						break;
				}
				#endregion
			}

			return RedirectToAction("DetailProduct", "Product", new { slug = ProductInfoViewModel.Slug });
		}
		#endregion
		#endregion

		#region (Basket)
		#region (Get)
		[HttpGet("basket")]
		public IActionResult Basket()
		{
			if (User.Identity.IsAuthenticated)
			{
				#region (User Is Authenticated)
				List<DataLayer.Entities.Orders.OrderDetail> OrderDetails = IOrderService.GetBasketForShowSync(User.Identity.Name);

				List<CoreLayer.ViewModels.Orders.BasketForShowViewModel> BasketForShowViewModels = CoreLayer.Mappers.Orders.OrdersMapper
					.OrderDetailsMapToBasketForShowViewModel(OrderDetails);

				return View(BasketForShowViewModels);
				#endregion
			}
			else
			{
				#region (User Is Not Authenticated)
				DataLayer.Entities.Orders.Order Order = ICookieHelper.GetBasket();

				if (Order != null)
				{
					List<DataLayer.Entities.Orders.OrderDetail> OrderDetails = Order.OrderDetails.ToList();

					List<CoreLayer.ViewModels.Orders.BasketForShowViewModel> BasketForShowViewModels = CoreLayer.Mappers.Orders.OrdersMapper
					  .OrderDetailsMapToBasketForShowViewModel(OrderDetails);

					return View(BasketForShowViewModels);
				}

				return View(null);
				#endregion
			}
		}
		#endregion
		#endregion

		#region (Decrease Item)
		#region (Post)
		[HttpPost("Decrease")]
		public IActionResult Decrease(int OrderId, int OrderDetailId)
		{
			if (User.Identity.IsAuthenticated)
			{
				#region (User Is Authenticated)
				CoreLayer.ViewModels.Orders.DecreaseItemResult Result = IOrderService.DecreaseItemSync(OrderId, OrderDetailId);

				switch (Result)
				{
					case CoreLayer.ViewModels.Orders.DecreaseItemResult.Success:
						SuccessAlert("تعداد یک محصول از سبد خرید شما کسر شد.");
						break;
					case CoreLayer.ViewModels.Orders.DecreaseItemResult.Error:
						ErrorAlert("!با خطا مواجه شد");
						break;
				}
				#endregion
			}
			else
			{
				#region (User Is Not Authenticated)
				CoreLayer.ViewModels.Orders.DecreaseItemResult Result = ICookieHelper.DecreaseItem(OrderId, OrderDetailId);

				switch (Result)
				{
					case CoreLayer.ViewModels.Orders.DecreaseItemResult.Success:
						SuccessAlert("تعداد یک محصول از سبد خرید شما کسر شد.");
						break;
					case CoreLayer.ViewModels.Orders.DecreaseItemResult.Error:
						ErrorAlert("!با خطا مواجه شد");
						break;
				}
				#endregion
			}

			return RedirectToAction("Basket");
		}
		#endregion
		#endregion

		#region (Increase Item)
		#region (Post)
		[HttpPost("Increase")]
		public IActionResult Increase(int OrderId, int OrderDetailId)
		{
			if (User.Identity.IsAuthenticated)
			{
				#region (User Is Authenticated)
				CoreLayer.ViewModels.Orders.IncreaseItemResult Result = IOrderService.IncreaseItemSync(OrderId, OrderDetailId);

				switch (Result)
				{
					case CoreLayer.ViewModels.Orders.IncreaseItemResult.Success:
						SuccessAlert("تعداد یک محصول به سبد خرید افزوده شد.");
						break;
					case CoreLayer.ViewModels.Orders.IncreaseItemResult.Error:
						ErrorAlert("!با خطا مواجه شد");
						break;
					case CoreLayer.ViewModels.Orders.IncreaseItemResult.ProductCountUnavailable:
						InfoAlert("!تعداد درخواستی از محصول موجود نمیباشد!");
						break;
				}
				#endregion
			}
			else
			{
				#region (User Is Not Authenticated)
				CoreLayer.ViewModels.Orders.IncreaseItemResult Result = ICookieHelper.IncreaseItem(OrderId, OrderDetailId);

				switch (Result)
				{
					case CoreLayer.ViewModels.Orders.IncreaseItemResult.Success:
						SuccessAlert("تعداد یک محصول به سبد خرید افزوده شد.");
						break;
					case CoreLayer.ViewModels.Orders.IncreaseItemResult.Error:
						ErrorAlert("!با خطا مواجه شد");
						break;
					case CoreLayer.ViewModels.Orders.IncreaseItemResult.ProductCountUnavailable:
						InfoAlert("!تعداد درخواستی از محصول موجود نمیباشد!");
						break;
				}
				#endregion
			}

			return RedirectToAction("Basket");
		}
		#endregion
		#endregion

		#region (Sync Basket)
		private async Task SyncBasket(int UserId)
		{
			DataLayer.Entities.Orders.Order Order = ICookieHelper.GetBasket();

			if (await IOrderService.MatchBasketAsync(UserId, Order))
			{
				ICookieHelper.DeleteBasket();
			}
		}
		#endregion

		#region (Get Order Sum)
		[HttpPost("Account/GetOrderSum")]
		public IActionResult GetOrderSum()
		{
			DataLayer.Entities.Orders.Order Order = ICookieHelper.GetBasket();

			if (Order != null)
			{
				var Sum = Order.Sum.ToString("#,0");

				return Json(new { status = "success", Sum });
			}
			else
			{
				return Json(new { status = "error", Sum = 0 });
			}
		}
		#endregion

		#region (Get Basket Details)
		[HttpPost("Account/GetBasketDetails")]
		public IActionResult GetBasketDetails()
		{
			if (User.Identity.IsAuthenticated)
			{
				#region (User Is Authenticated)
				List<DataLayer.Entities.Orders.OrderDetail> OrderDetails = IOrderService.GetBasketForShowSync(User.Identity.Name);

				if (OrderDetails != null && OrderDetails.Count > 0)
				{
					int OrderSum = IOrderService.GetOrderSumForShowSync(OrderDetails[0].OrderId);

					List<CoreLayer.ViewModels.Orders.BasketForShowViewModel> BasketForShowViewModels = CoreLayer.Mappers.Orders.OrdersMapper
						.OrderDetailsMapToBasketForShowViewModel(OrderDetails);

					return Json(new { status = "success", basket = BasketForShowViewModels, orderSum = $"{OrderSum:0,#}" });
				}

				return Json(new { status = "error" });
				#endregion
			}
			else
			{
				#region (User Is Not Authenticated)
				DataLayer.Entities.Orders.Order Order = ICookieHelper.GetBasket();

				if (Order != null)
				{
					List<DataLayer.Entities.Orders.OrderDetail> OrderDetails = Order.OrderDetails.ToList();

					if (OrderDetails != null && OrderDetails.Count > 0)
					{
						string Sum = Order.Sum.ToString("#,0");

						List<CoreLayer.ViewModels.Orders.BasketForShowViewModel> BasketForShowViewModels = CoreLayer.Mappers.Orders.OrdersMapper
					  .OrderDetailsMapToBasketForShowViewModel(OrderDetails);

						return Json(new { status = "success", basket = BasketForShowViewModels, orderSum = Sum });
					}
				}

				return Json(new { status = "error" });
				#endregion
			}
		}
		#endregion

		#region (Online Payment)
		[Route("OnlinePayment/{Id:int}")]
		public async Task<IActionResult> OnlinePayment(int Id)
		{
			string Request = HttpContext.Request.Query["Status"].ToString();
			string Authority = HttpContext.Request.Query["Authority"].ToString();

			ViewBag.IsSuccess = false;

			if (Request != "" && Request.ToLower() == "ok" && Authority != null)
			{
				DataLayer.Entities.Orders.Order Order = await IOrderService.GetOrderByIdAsync(Id);

				if (Order == null)
				{
					CoreLayer.Software.Log.AddInformation("[OnlinePayment] Order Is Null!");
					return NotFound();
				}

				try
				{
					string AuthorityVerify = Authority;

					string url = "https://api.zarinpal.com/pg/v4/payment/verify.json?merchant_id=" +
					   Merchant + "&amount="
					   + Order.Sum * 10 + "&authority="
					   + AuthorityVerify;

					var client = new RestClient(url);
					client.Timeout = -1;

					var request = new RestRequest(Method.POST);

					request.AddHeader("accept", "application/json");

					request.AddHeader("content-type", "application/json");

					IRestResponse response = client.Execute(request);

					Newtonsoft.Json.Linq.JObject jodata = Newtonsoft.Json.Linq.JObject.Parse(response.Content);
					string data = jodata["data"].ToString();

					Newtonsoft.Json.Linq.JObject jo = Newtonsoft.Json.Linq.JObject.Parse(response.Content);
					string errors = jo["errors"].ToString();

					if (data != "[]")
					{
						string refid = jodata["data"]["ref_id"].ToString();
						ViewBag.RefCode = refid;
						ViewBag.OrderCode = Order.Id;
						ViewBag.IsSuccess = true;

						Order.Finally = true;

						await IOrderService.UpdateOrderAsync(Order);

						ISmsSender.SendSms($"{Order.User.Name}", Order.User.Mobile, CoreLayer.Utilities.Senders.SmsType.OrderPaid);

						return View();
					}
					else if (errors != "[]")
					{
						ViewBag.IsSuccess = false;

						CoreLayer.Software.Log.AddInformation($"[OnlinePayment] Pay for {Order.UserId} Is faild!");

						return View();
					}
				}
				catch (Exception Exception)
				{
					CoreLayer.Software.Log.AddInformation($"[OnlinePayment] {Exception.Message}");
				}
			}

			return View();
		}
		#endregion

		#region (Confirmed Order)
		[HttpPost("confirmedOrder")]
		public async Task<IActionResult> ConfirmedOrder(string Name, string Family, string Mobile)
		{
			if (User.Identity.IsAuthenticated)
			{
				return RedirectToAction("Checkouts", "Account");
			}

			if (string.IsNullOrEmpty(Name) || string.IsNullOrEmpty(Family) || string.IsNullOrEmpty(Mobile))
			{
				return RedirectToAction("Basket", "Account");
			}

			DataLayer.Entities.Users.User UserExist = await IAccountService.GetUserByMobileAsync(Mobile);

			if (UserExist != null)
			{
				InfoAlert("با شماره موبایل وارد شده یک حساب کاربری وجود دارد لطفا جهت ادامه فرایند خرید وارد سایت شوید.");

				return RedirectToAction("Login", new { ReturnUrl = "checkouts" });
			}
			else
			{

				CoreLayer.ViewModels.Account.AddUserResult Result = await IAccountService.AddUserAsync(new CoreLayer.ViewModels.Account.AddUserViewModel
				{
					Name = Name,
					Family = Family,
					Mobile = Mobile,
					UserName = Mobile,
					Password = Mobile,
					Type = DataLayer.Entities.Users.UserType.Member,
					Email = null,
				});

				switch (Result)
				{

					case CoreLayer.ViewModels.Account.AddUserResult.Success:

						ISmsSender.SendSms($"{Mobile}", Mobile, CoreLayer.Utilities.Senders.SmsType.ConfirmedOrderFromUnAuthorizedUser);

						SuccessAlert("نام کاربری و کلمه عبور برای شما پیامک شد لطفا جهت ادامه خرید وارد سایت شوید.");

						return RedirectToAction("Login", new { ReturnUrl = "checkouts" });

					default:
						ErrorAlert("خطایی رخ داده است دقایقی دیگر امتحان نمایید!");

						return RedirectToAction("Basket");
				}
			}
		}
		#endregion
	}
}
