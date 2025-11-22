using CoreLayer.ViewModels.Filter;
using CoreLayer.ViewModels.Orders;
using CoreLayer.ViewModels.Orders.OrderDetails;
using CoreLayer.ViewModels.Product.OrderDetails;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CoreLayer.Services.Orders
{
	public interface IOrderService
	{
		OrderFilterViewModel GetOrdersByFilter(OrderFilterViewModel OrderFilterViewModel);
		Task<DataLayer.Entities.Orders.Order> GetOrderByIdAsync(int Id);
		DataLayer.Entities.Orders.Order GetOrderByIdSync(int Id);
		Task<AddOrderResult> AddOrderAsync(AddOrderViewModel AddOrderViewModel);
		Task<EditOrderResult> EditOrderAsync(EditOrderViewModel EditOrderViewModel);
		Task<DeleteOrderResult> DeleteOrderAsync(int Id);
		DeleteOrderResult DeleteOrderSync(int Id);

		Task<ChangeOrderTypeResult> ChangeOrderTypeAsync(int Id, DataLayer.Entities.Orders.OrderType Type);
		Task<List<DataLayer.Entities.Orders.OrderDetail>> GetOrderDetailsByOrderIdAsync(int Id);
		Task<DataLayer.Entities.Orders.OrderDetail> GetOrderDetailByIdAsync(int Id);
		DataLayer.Entities.Orders.OrderDetail GetOrderDetailByIdSync(int Id);
		Task<AddOrderDetailResult> AddOrderDetailAsync(AddOrderDetailViewModel AddOrderDetailViewModel);
		Task<EditOrderDetailResult> EditOrderDetailAsync(EditOrderDetailViewModel EditOrderDetailViewModel);
		Task<DeleteOrderDetailResult> DeleteOrderDetailAsync(int Id);
		DeleteOrderDetailResult DeleteOrderDetailSync(int Id);


		Task<DataLayer.Entities.Users.User> GetUserByUserNameAsync(string UserName);
		DataLayer.Entities.Users.User GetUserByUserNameSync(string UserName);
		List<DataLayer.Entities.Orders.OrderDetail> GetBasketForShowSync(string UserName);
		DataLayer.Entities.Orders.Order GetOpenOrderByUserIdSync(int UserId);

		DataLayer.Entities.Orders.OrderDetail GetOrderDetailByOrderIdAndProductIdSync(int OrderId, int ProductId);
		Task<List<DataLayer.Entities.Orders.Order>> GetOrdersListByUserNameAsync(string UserName);
		DataLayer.Entities.Product.Product GetProductByIdSync(int ProductId);
		DataLayer.Entities.Product.ProductSub GetProductSubSync(int ProductId, string ColorName, DataLayer.Entities.Product.Sizing Size);

		AddOrderDetailToOrderResult AddOrderDetailToOrderSync(int OrderId, int ProductId, ProductInfoViewModel ProductInfoViewModel);
		AddItemToBasketResult AddItemToBasketSync(string UserName, int ProductId, ProductInfoViewModel ProductInfoViewModel);

		bool AddOrderSync(int UserId, out int OrderId);
		AddItemCountResult AddItemCount(int OrderDetailId, int ProductId, DataLayer.Entities.Product.ProductSub ProductSub, ProductInfoViewModel ProductInfoViewModel = null);
		bool UpdateOrderSync(int OrderId);

		int GetOrderSumForShowSync(int OrderId);

		IncreaseItemResult IncreaseItemSync(int OrderId, int OrderDetailId);
		DecreaseItemResult DecreaseItemSync(int OrderId, int OrderDetailId);

		CheckoutsDetailViewModel GetCheckoutsDetailViewModelSync(string UserName);

		Task<bool> MatchBasketAsync(int UserName, DataLayer.Entities.Orders.Order Order);

		Task<bool> AddOrderDetailFromBasketAsync(DataLayer.Entities.Orders.OrderDetail OrderDetail, int? OrderId = null, int? OrderDetailId = null);

		Task<TrackOrderResult> TrackOrderAsync(int OrderId);

		OrdersPdfViewModel GetOrdersPdfViewModelSync(int OrderId);

		Task<bool> UpdateOrderAsync(DataLayer.Entities.Orders.Order Order);
	}
}
