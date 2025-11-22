using Microsoft.AspNetCore.Mvc;
using Rotativa.AspNetCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace UI.Areas.Admin.Controllers
{
	public class OrdersController : BaseController
	{
		#region (Dependency Injection)
		private readonly CoreLayer.Services.Orders.IOrderService IOrderService;
		public OrdersController(CoreLayer.Services.Orders.IOrderService IOrderService)
		{
			this.IOrderService = IOrderService;
		}
		#endregion

		#region (Index)
		#region (Get)
		[HttpGet("Admin/Orders")]
		public IActionResult Index(CoreLayer.ViewModels.Filter.OrderFilterViewModel OrderFilterViewModel)
		{
			return View(IOrderService.GetOrdersByFilter(OrderFilterViewModel));
		}
		#endregion
		#endregion

		#region (Add)
		#region (Get)
		[HttpGet("Admin/Orders/Add")]
		public IActionResult AddOrder()
		{
			return View();
		}
		#endregion

		#region (Post)
		[HttpPost("Admin/Orders/Add")]
		public async Task<IActionResult> AddOrder(CoreLayer.ViewModels.Orders.AddOrderViewModel AddOrderViewModel)
		{
			if (!ModelState.IsValid)
			{
				#region (Client Side Error)
				return View(AddOrderViewModel);
				#endregion
			}

			CoreLayer.ViewModels.Orders.AddOrderResult Result = await IOrderService.AddOrderAsync(AddOrderViewModel);

			switch (Result)
			{
				#region (Result)
				case CoreLayer.ViewModels.Orders.AddOrderResult.Error:
					ErrorAlert("ثبت سفارش با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Orders.AddOrderResult.Success:
					SuccessAlert("ثبت سفارش با موفقیت انجام شد.");
					break;
					#endregion
			}

			return RedirectToAction("Index");
		}
		#endregion
		#endregion

		#region (Edit)
		#region (Get)
		[HttpGet("Admin/Orders/Edit/{Id}")]
		public IActionResult EditOrder(int Id)
		{
			DataLayer.Entities.Orders.Order Order = IOrderService.GetOrderByIdSync(Id);

			#region (Order Not Found)
			if (Order == null)
			{
				return NotFound();
			}
			#endregion

			CoreLayer.ViewModels.Orders.EditOrderViewModel EditOrderViewModel = CoreLayer.Mappers.Orders.OrdersMapper.OrderMapToEditOrderViewModel(Order);

			return View(EditOrderViewModel);
		}
		#endregion

		#region (Post)
		[HttpPost("Admin/Orders/Edit/{Id}")]
		public async Task<IActionResult> EditOrder(CoreLayer.ViewModels.Orders.EditOrderViewModel EditOrderViewModel)
		{
			if (!ModelState.IsValid)
			{
				#region (Client Side Error)
				return View(EditOrderViewModel);
				#endregion
			}

			CoreLayer.ViewModels.Orders.EditOrderResult Result = await IOrderService.EditOrderAsync(EditOrderViewModel);

			switch (Result)
			{
				#region (Result)
				case CoreLayer.ViewModels.Orders.EditOrderResult.Error:
					ErrorAlert("ویرایش سفارش با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Orders.EditOrderResult.Success:
					SuccessAlert("ویرایش سفارش با موفقیت انجام شد.");
					break;
					#endregion
			}

			return RedirectToAction("Index");
		}
		#endregion
		#endregion

		#region (Delete)
		#region (Post)
		[HttpPost("Admin/Orders/Delete/{Id}")]
		public async Task<IActionResult> DeleteOrder(int Id)
		{
			CoreLayer.ViewModels.Orders.DeleteOrderResult Result = await IOrderService.DeleteOrderAsync(Id);

			switch (Result)
			{
				#region (Result)
				case CoreLayer.ViewModels.Orders.DeleteOrderResult.CanNotRemove:
					ErrorAlert("امکان حذف سفارش وجود ندارد!");
					break;
				case CoreLayer.ViewModels.Orders.DeleteOrderResult.Error:
					ErrorAlert("حذف سفارش با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Orders.DeleteOrderResult.Success:
					SuccessAlert("حذف سفارش با موفقیت انجام شد.");
					break;
					#endregion
			}

			return RedirectToAction("Index");
		}
		#endregion
		#endregion

		#region (Change Order Type)
		#region (Post)
		[HttpPost("Admin/Orders/ChangeOrderType/{Id}")]
		public async Task<IActionResult> ChangeOrderType(int Id, DataLayer.Entities.Orders.OrderType Type)
		{
			CoreLayer.ViewModels.Orders.ChangeOrderTypeResult Result = await IOrderService.ChangeOrderTypeAsync(Id, Type);

			switch (Result)
			{
				#region (Result)
				case CoreLayer.ViewModels.Orders.ChangeOrderTypeResult.Error:
					ErrorAlert("عملیات با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Orders.ChangeOrderTypeResult.Success:
					SuccessAlert("عملیات با موفقیت انجام شد.");
					break;
					#endregion
			}

			return RedirectToAction("DetailOrder", new { Id });
		}
		#endregion
		#endregion

		#region (Detail)
		#region (Get)
		[HttpGet("Admin/Orders/Detail/{Id}")]
		public async Task<IActionResult> DetailOrder(int Id)
		{
			DataLayer.Entities.Orders.Order Order = await IOrderService.GetOrderByIdAsync(Id);

			if (Order == null)
			{
				return NotFound();
			}

			return View(Order);
		}
		#endregion
		#endregion

		#region (Order Details)
		#region (Index)
		[HttpGet("Admin/OrderDetails/{OrderId:int}")]
		public async Task<IActionResult> OrderDetails(int OrderId)
		{
			ViewBag.OrderId = OrderId;

			List<DataLayer.Entities.Orders.OrderDetail> OrderDetails = await IOrderService.GetOrderDetailsByOrderIdAsync(OrderId);

			return View(OrderDetails);
		}
		#endregion

		#region (Add)
		#region (Get)
		[HttpGet("Admin/OrderDetails/Add/{OrderId}")]
		public IActionResult AddOrderDetails(int OrderId)
		{
			ViewBag.OrderId = OrderId;

			return View();
		}
		#endregion

		#region (Post)
		[HttpPost("Admin/OrderDetails/Add/{OrderId}")]
		public async Task<IActionResult> AddOrderDetails(CoreLayer.ViewModels.Orders.OrderDetails.AddOrderDetailViewModel AddOrderDetailViewModel)
		{
			ViewBag.OrderId = AddOrderDetailViewModel.OrderId;

			if (!ModelState.IsValid)
			{
				#region (Client Side Error)
				return View(AddOrderDetailViewModel);
				#endregion
			}

			CoreLayer.ViewModels.Orders.OrderDetails.AddOrderDetailResult Result = await IOrderService.AddOrderDetailAsync(AddOrderDetailViewModel);

			switch (Result)
			{
				#region (Result)
				case CoreLayer.ViewModels.Orders.OrderDetails.AddOrderDetailResult.Error:
					ErrorAlert("ثبت محصول به سفارش با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Orders.OrderDetails.AddOrderDetailResult.Success:
					SuccessAlert("ثبت محصول به سفارش با موفقیت انجام شد.");
					break;
					#endregion
			}

			return RedirectToAction("OrderDetails", new { AddOrderDetailViewModel.OrderId });
		}
		#endregion
		#endregion

		#region (Edit)
		#region (Get)
		[HttpGet("Admin/OrderDetails/Edit/{Id}")]
		public IActionResult EditOrderDetails(int Id)
		{
			DataLayer.Entities.Orders.OrderDetail OrderDetail = IOrderService.GetOrderDetailByIdSync(Id);

			#region (Order Detail Not Found)
			if (OrderDetail == null)
			{
				return NotFound();
			}
			#endregion

			CoreLayer.ViewModels.Orders.OrderDetails.EditOrderDetailViewModel EditOrderDetailViewModel = CoreLayer.Mappers.Orders.OrdersMapper.OrderDetailMapToEditOrderDetailViewModel(OrderDetail);

			return View(EditOrderDetailViewModel);
		}
		#endregion

		#region (Post)
		[HttpPost("Admin/OrderDetails/Edit/{Id}")]
		public async Task<IActionResult> EditOrderDetails(CoreLayer.ViewModels.Orders.OrderDetails.EditOrderDetailViewModel EditOrderDetailViewModel)
		{
			if (!ModelState.IsValid)
			{
				#region (Client Side Error)
				return View(EditOrderDetailViewModel);
				#endregion
			}

			CoreLayer.ViewModels.Orders.OrderDetails.EditOrderDetailResult Result = await IOrderService.EditOrderDetailAsync(EditOrderDetailViewModel);

			switch (Result)
			{
				#region (Result)
				case CoreLayer.ViewModels.Orders.OrderDetails.EditOrderDetailResult.Error:
					ErrorAlert("ویرایش محصول سفارش با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Orders.OrderDetails.EditOrderDetailResult.Success:
					SuccessAlert("ویرایش محصول سفارش با موفقیت انجام شد.");
					break;
					#endregion
			}

			return RedirectToAction("OrderDetails", new { EditOrderDetailViewModel.OrderId });
		}
		#endregion
		#endregion

		#region (Detail)
		#region (Get)
		[HttpGet("Admin/OrderDetails/Detail/{Id}")]
		public async Task<IActionResult> DetailOrderDetails(int Id)
		{
			DataLayer.Entities.Orders.OrderDetail OrderDetail = await IOrderService.GetOrderDetailByIdAsync(Id);

			if (OrderDetail == null)
			{
				return NotFound();
			}

			return View(OrderDetail);
		}
		#endregion
		#endregion

		#region (Delete)
		#region (Post)
		[HttpPost("Admin/OrderDetails/Delete/{Id}")]
		public async Task<IActionResult> DeleteOrderDetails(int Id)
		{
			CoreLayer.ViewModels.Orders.OrderDetails.DeleteOrderDetailResult Result = await IOrderService.DeleteOrderDetailAsync(Id);

			switch (Result)
			{
				#region (Result)
				case CoreLayer.ViewModels.Orders.OrderDetails.DeleteOrderDetailResult.Error:
					ErrorAlert("حذف محصول سفارش با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Orders.OrderDetails.DeleteOrderDetailResult.Success:
					SuccessAlert("حذف  محصول سفارش با موفقیت انجام شد.");
					break;
					#endregion
			}
			// Order Detail For One Order 

			return RedirectToAction("Index");
		}
		#endregion
		#endregion
		#endregion

		#region (Orders To PDF)
		[HttpGet("OrdersPDF/{OrderId}")]
		public IActionResult OrdersPDF(int OrderId)
		{
			CoreLayer.ViewModels.Orders.OrdersPdfViewModel OrdersPdfViewModel = IOrderService.GetOrdersPdfViewModelSync(OrderId);

			return new ViewAsPdf(OrdersPdfViewModel, ViewData)
			{
				PageMargins = new Rotativa.AspNetCore.Options.Margins() { Top = 20, Right = 20, Bottom = 20, Left = 20 },
				PageOrientation = Rotativa.AspNetCore.Options.Orientation.Landscape,
			};
		}
		#endregion
	}
}
