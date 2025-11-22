using CoreLayer.ViewModels.Account.Orders;
using CoreLayer.ViewModels.Orders;
using CoreLayer.ViewModels.Orders.OrderDetails;
using System.Collections.Generic;

namespace CoreLayer.Mappers.Orders
{
	public class OrdersMapper
	{
		#region (User Orders Map To Orders List For Show)
		public static List<OrdersListForShowViewModel> UserOrdersMapToOrdersListForShowViewModel(List<DataLayer.Entities.Orders.Order> Orders)
		{
			if (Orders == null || Orders != null && Orders.Count < 0)
			{
				return null;
			}

			List<OrdersListForShowViewModel> OrdersListForShowViewModels = new List<OrdersListForShowViewModel>();

			for (int Index = 0; Index < Orders.Count; Index++)
			{
				OrdersListForShowViewModel OrdersListForShowViewModel = new OrdersListForShowViewModel()
				{
					Id = Orders[Index].Id,
					UserId = Orders[Index].UserId,
					Type = Orders[Index].Type,
					Sum = Orders[Index].Sum,
					Finally = Orders[Index].Finally,
					CreatedDate = Orders[Index].CreatedDate,
				};

				OrdersListForShowViewModels.Add(OrdersListForShowViewModel);
			}

			return OrdersListForShowViewModels;
		}
		#endregion

		#region (Order Details Map To Order Details List For Show)
		public static List<OrderDetailsListForShowViewModel> OrderDetailsMapToOrderDetailsListForShowViewModel(List<DataLayer.Entities.Orders.OrderDetail> OrderDetails)
		{
			if (OrderDetails == null || OrderDetails != null && OrderDetails.Count < 0)
			{
				return null;
			}

			List<OrderDetailsListForShowViewModel> OrderDetailsListForShowViewModels = new List<OrderDetailsListForShowViewModel>();

			for (int Index = 0; Index < OrderDetails.Count; Index++)
			{
				OrderDetailsListForShowViewModel OrderDetailsListForShowViewModel = new OrderDetailsListForShowViewModel()
				{
					ItemCode = OrderDetails[Index].ItemCode,
					ItemName = OrderDetails[Index].ItemName,
					ItemColorName = OrderDetails[Index].ItemColorName,
					ItemCount = OrderDetails[Index].ItemCount,
					ItemPrice = OrderDetails[Index].ItemPrice,
					ItemSize = OrderDetails[Index].ItemDetail.Replace(",", " "),
					SumPrice = OrderDetails[Index].ItemPrice * OrderDetails[Index].ItemCount,
				};

				OrderDetailsListForShowViewModels.Add(OrderDetailsListForShowViewModel);
			}

			return OrderDetailsListForShowViewModels;
		}
		#endregion

		#region (Order Map To Edit Order View Model)
		public static EditOrderViewModel OrderMapToEditOrderViewModel(DataLayer.Entities.Orders.Order Order)
		{
			return new EditOrderViewModel
			{
				OrderId = Order.Id,
				UserName = Order.User.UserName,
				Finally = Order.Finally,
				Sum = Order.Sum,
				Type = Order.Type,
				TrackingCode = Order.TrackingCode,
			};
		}
		#endregion

		#region (Order Detail Map To Edit Order Detail View Model)
		public static EditOrderDetailViewModel OrderDetailMapToEditOrderDetailViewModel(DataLayer.Entities.Orders.OrderDetail OrderDetail)
		{
			return new EditOrderDetailViewModel
			{
				Id = OrderDetail.Id,
				OrderId = OrderDetail.OrderId,
				ItemCode = OrderDetail.ItemCode,
				ItemColorName = OrderDetail.ItemColorName,
				ItemCount = OrderDetail.ItemCount,
				ItemDetail = OrderDetail.ItemDetail,
				ItemPrice = OrderDetail.ItemPrice,
			};
		}
		#endregion

		#region (Order Details Map To Basket For Show View Model)
		public static List<BasketForShowViewModel> OrderDetailsMapToBasketForShowViewModel(List<DataLayer.Entities.Orders.OrderDetail> OrderDetails)
		{
			if (OrderDetails == null || OrderDetails != null && OrderDetails.Count < 0)
			{
				return null;
			}

			List<BasketForShowViewModel> BasketForShowViewModels = new List<BasketForShowViewModel>();

			for (int Index = 0; Index < OrderDetails.Count; Index++)
			{
				BasketForShowViewModel BasketForShowViewModel = new BasketForShowViewModel()
				{
					Id = OrderDetails[Index].Id,
					OrderId = OrderDetails[Index].OrderId,
					ProductId = OrderDetails[Index].ProductId,
					ItemCode = OrderDetails[Index].ItemCode,
					ItemName = OrderDetails[Index].ItemName,
					ItemColorName = OrderDetails[Index].ItemColorName,
					ItemCount = OrderDetails[Index].ItemCount,
					ItemPrice = OrderDetails[Index].ItemPrice,
					ImageName = OrderDetails[Index].ItemImageName,
					ItemSlug = OrderDetails[Index].ItemSlug,
					SumPrice = OrderDetails[Index].ItemPrice * OrderDetails[Index].ItemCount,
				};

				BasketForShowViewModels.Add(BasketForShowViewModel);
			}

			return BasketForShowViewModels;
		}
		#endregion
	}
}
