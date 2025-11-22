using CoreLayer.Services.Configs;
using Microsoft.AspNetCore.Mvc;
using CoreLayer.Services.Orders;

namespace UI.Controllers
{
	public class HomeController : BaseController
	{
		#region ( Dependency Injection )
		protected IOrderService OrderService { get; }
		protected IConfigService ConfigService { get; }

		public HomeController(IOrderService orderService, IConfigService configService)
		{
			OrderService = orderService;
			ConfigService = configService;
		}
		#endregion

		#region ( Index )
		[Route("/")]
		public IActionResult Index()
		{
			return View();
		}
		#endregion

		#region ( Contact )
		[Route("/contact")]
		public async Task<IActionResult> Contact()
		{
			var model = await ConfigService.GetContactUsDefaultAsync();

			return View(model);
		}
		#endregion

		#region ( Track Orders )
		#region (Get)
		[HttpGet("/trackOrders")]
		public IActionResult TrackOrders()
		{
			return View();
		}
		#endregion

		#region (Post)
		[HttpPost("/trackOrders"), ValidateAntiForgeryToken]
		public async Task<IActionResult> TrackOrders(int OrderId)
		{
			CoreLayer.ViewModels.Orders.TrackOrderResult Result = await OrderService.TrackOrderAsync(OrderId);

			switch (Result)
			{
				case CoreLayer.ViewModels.Orders.TrackOrderResult.Error:
					ErrorAlert("خطایی رخ داد!");
					break;
				case CoreLayer.ViewModels.Orders.TrackOrderResult.NotFound:
					InfoAlert("سفارشی یافت نشد");
					break;
				case CoreLayer.ViewModels.Orders.TrackOrderResult.NotPay:
					InfoAlert("سفارش شما پرداخت نشده است");
					break;
				case CoreLayer.ViewModels.Orders.TrackOrderResult.WaitConfirmed:
					InfoAlert("سفارش شما تایید نشده است");
					break;
				case CoreLayer.ViewModels.Orders.TrackOrderResult.Confirmed:
					InfoAlert("سفارش شما ثبت شده است");
					break;
				case CoreLayer.ViewModels.Orders.TrackOrderResult.Collecting:
					InfoAlert("سفارش شما در حال آماده سازی میباشد");
					break;
				case CoreLayer.ViewModels.Orders.TrackOrderResult.Sending:
					InfoAlert("سفارش در حال ارسال میباشد");
					break;
				case CoreLayer.ViewModels.Orders.TrackOrderResult.Sent:
					InfoAlert("سفارش شما ارسال شده است");
					break;
				case CoreLayer.ViewModels.Orders.TrackOrderResult.Returned:
					InfoAlert("سفارش شما به فروشگاه برگشت خورد");
					break;
			}

			return View();
		}
		#endregion
		#endregion
	}
}
