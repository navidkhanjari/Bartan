using System;
using System.Collections.Generic;
using System.Linq;
using CookieManager;
using Microsoft.AspNetCore.Http;

namespace CoreLayer.Utilities.Cookie
{
	public class CookieHelper : ICookieHelper
	{
		#region (Fields)
		private const string BasketCookieName = "Basket";
		#endregion

		#region (Dependency Injection)
		private readonly ICookieManager ICookieManager;
		private readonly Services.Orders.IOrderService IOrderService;

		public CookieHelper(ICookieManager ICookieManager, Services.Orders.IOrderService IOrderService)
		{
			this.ICookieManager = ICookieManager;
			this.IOrderService = IOrderService;
		}
		#endregion

		#region (Get Basket)
		public DataLayer.Entities.Orders.Order GetBasket()
		{
			return ICookieManager.Get<DataLayer.Entities.Orders.Order>(BasketCookieName);
		}
		#endregion

		#region (Delete Basket)
		public void DeleteBasket()
		{
			ICookieManager.Remove(BasketCookieName);
		}
		#endregion

		#region (Add Item To Basket)
		public ViewModels.Orders.OrderDetails.AddItemToBasketResult AddItemToBasket(ViewModels.Product.OrderDetails.ProductInfoViewModel ProductInfoViewModel)
		{
			DataLayer.Entities.Orders.Order OpenOrder = GetBasket();

			#region (Find Product)
			DataLayer.Entities.Product.Product Product = IOrderService.GetProductByIdSync(ProductInfoViewModel.Id);

			if (Product == null)
			{
				return ViewModels.Orders.OrderDetails.AddItemToBasketResult.Error;
			}
			#endregion

			#region (Find Current Product Sub)
			DataLayer.Entities.Product.ProductSub ProductSub = IOrderService.GetProductSubSync(Product.Id, ProductInfoViewModel.ColorName, ProductInfoViewModel.Size);

			if (ProductSub == null)
			{
				return ViewModels.Orders.OrderDetails.AddItemToBasketResult.Error;
			}
			else
			{
				if (ProductSub.Count < ProductInfoViewModel.Count)
				{
					return ViewModels.Orders.OrderDetails.AddItemToBasketResult.ProductCountUnavailable;
				}
			}
			#endregion

			if (OpenOrder == null)
			{
				#region (User Have Not Open Order)
				#region (Add Order)
				DataLayer.Entities.Orders.Order Order = new DataLayer.Entities.Orders.Order();

				Order.Id = 1;
				Order.UserId = 1;
				Order.Finally = false;
				Order.Description = null;
				Order.Sum = 0;
				Order.UseDiscoutCode = false;
				Order.OffPrice = 0;
				Order.CreatedBy = "SYSTEM";
				Order.CreatedDate = DateTime.Now;
				#endregion

				#region (Add Order Detail)
				DataLayer.Entities.Orders.OrderDetail OrderDetail = new DataLayer.Entities.Orders.OrderDetail();

				OrderDetail.Id = GenerateId();
				OrderDetail.OrderId = Order.Id;
				OrderDetail.ProductId = Product.Id;

				OrderDetail.ItemCode = ProductInfoViewModel.Code;
				OrderDetail.ItemColorName = ProductInfoViewModel.ColorName;
				OrderDetail.ItemDetail = $"{OrderDetail.ItemDetail}{ProductInfoViewModel.Size}({ProductInfoViewModel.Count}){ProductInfoViewModel.ColorName},";
				OrderDetail.ItemCount = ProductInfoViewModel.Count;
				OrderDetail.ItemName = Product.Title;
				OrderDetail.ItemImageName = Product.ImageName;
				OrderDetail.ItemSlug = Product.Slug;

				if (Product.Off)
				{
					OrderDetail.ItemPrice = Product.OffPrice;
				}
				else
				{
					OrderDetail.ItemPrice = Product.Price;
				}

				OrderDetail.ItemImageName = Product.ImageName;

				OrderDetail.CreatedDate = DateTime.Now;
				OrderDetail.CreatedBy = "SYSTEM";
				#endregion

				#region (Add Order Detail To Order)
				Order.OrderDetails.Add(OrderDetail);
				#endregion

				UpdateOrder(Order);

				SetCookie(Order);

				return ViewModels.Orders.OrderDetails.AddItemToBasketResult.Success;
				#endregion
			}
			else
			{
				#region (User Have Open Order)
				if (OpenOrder.OrderDetails.Any(OD => OD.ProductId == Product.Id))
				{
					#region (Order Detail Exist Before)
					DataLayer.Entities.Orders.OrderDetail OrderDetail = OpenOrder.OrderDetails.Where(OD => OD.ProductId == Product.Id).Single();

					if (OrderDetail.ItemCount + ProductInfoViewModel.Count > ProductSub.Count)
					{
						return ViewModels.Orders.OrderDetails.AddItemToBasketResult.ProductCountUnavailable;
					}

					if (ProductInfoViewModel != null)
					{
						OrderDetail.ItemCount = OrderDetail.ItemCount + ProductInfoViewModel.Count;
						OrderDetail.ItemDetail = $"{OrderDetail.ItemDetail}{ProductInfoViewModel.Size}({ProductInfoViewModel.Count}){ProductInfoViewModel.ColorName},";
					}
					else
					{
						OrderDetail.ItemCount = OrderDetail.ItemCount + 1;
						OrderDetail.ItemDetail = OrderDetail.ItemDetail;
					}
					#endregion

					UpdateOrder(OpenOrder);

					SetCookie(OpenOrder);

					return ViewModels.Orders.OrderDetails.AddItemToBasketResult.Success;
				}
				else
				{
					#region (Order Detail Is Not Exist In Order)
					#region (Add New Order Detail)
					DataLayer.Entities.Orders.OrderDetail OrderDetail = new DataLayer.Entities.Orders.OrderDetail();

					OrderDetail.Id = GenerateId();
					OrderDetail.OrderId = OpenOrder.Id;
					OrderDetail.ProductId = Product.Id;

					OrderDetail.ItemCode = ProductSub.Code;
					OrderDetail.ItemColorName = ProductSub.ColorName.Trim();
					OrderDetail.ItemDetail = $"{OrderDetail.ItemDetail}{ProductInfoViewModel.Size}({ProductInfoViewModel.Count}){ProductInfoViewModel.ColorName},";
					OrderDetail.ItemName = Product.Title;
					OrderDetail.ItemCount = ProductInfoViewModel.Count;
					OrderDetail.ItemSlug = Product.Slug;
					OrderDetail.ItemImageName = Product.ImageName;

					if (Product.Off)
					{
						OrderDetail.ItemPrice = Product.OffPrice;
					}
					else
					{
						OrderDetail.ItemPrice = Product.Price;
					}

					OrderDetail.ItemImageName = Product.ImageName;
					OrderDetail.CreatedBy = "SYSTEM";
					OrderDetail.CreatedDate = DateTime.Now;
					#endregion

					#region (Add Order Detail To Order)
					OpenOrder.OrderDetails.Add(OrderDetail);
					#endregion

					UpdateOrder(OpenOrder);

					SetCookie(OpenOrder);

					return ViewModels.Orders.OrderDetails.AddItemToBasketResult.Success;
					#endregion
				}
				#endregion
			}
		}
		#endregion

		#region (Increase)
		public ViewModels.Orders.IncreaseItemResult IncreaseItem(int OrderId, int OrderDetailId)
		{
			DataLayer.Entities.Orders.Order Order = GetBasket();

			if (Order == null)
			{
				return ViewModels.Orders.IncreaseItemResult.Error;
			}

			DataLayer.Entities.Orders.OrderDetail OrderDetail = Order.OrderDetails.SingleOrDefault(OD => OD.Id == OrderDetailId);

			if (OrderDetail == null)
			{
				return ViewModels.Orders.IncreaseItemResult.Error;
			}

			if (OrderDetail.ItemCount + 1 > OrderDetail.ItemCount)
			{
				return ViewModels.Orders.IncreaseItemResult.ProductCountUnavailable;
			}

			List<string> Items = OrderDetail.ItemDetail.Split(",").ToList();

			string SelectedItem = Items[0].ToString();

			int Count = SelectedItem.GetItemCount();

			int NewCount = Count + 1;

			string ReplacedString = SelectedItem.ReplaceNewItemCount(NewCount);

			string NewItemDetail = "";

			NewItemDetail += ReplacedString;

			for (int Index = 1; Index < Items.Count; Index++)
			{
				if (!string.IsNullOrEmpty(Items[Index]))
				{
					NewItemDetail += $"{Items[Index]},";
				}
			}

			OrderDetail.ItemDetail = NewItemDetail;
			OrderDetail.ItemCount += 1;

			UpdateOrder(Order);

			SetCookie(Order);

			return ViewModels.Orders.IncreaseItemResult.Success;
		}
		#endregion

		#region (Decrease)
		public ViewModels.Orders.DecreaseItemResult DecreaseItem(int OrderId, int OrderDetailId)
		{
			DataLayer.Entities.Orders.Order Order = GetBasket();

			if (Order == null)
			{
				return ViewModels.Orders.DecreaseItemResult.Error;
			}

			DataLayer.Entities.Orders.OrderDetail OrderDetail = Order.OrderDetails.SingleOrDefault(OD => OD.Id == OrderDetailId);

			if (OrderDetail == null)
			{
				return ViewModels.Orders.DecreaseItemResult.Error;
			}

			if (OrderDetail.ItemCount == 1)
			{
				Order.OrderDetails.Remove(OrderDetail);

				SetCookie(Order);

				return ViewModels.Orders.DecreaseItemResult.Success;
			}

			List<string> Items = OrderDetail.ItemDetail.Split(",").ToList();

			string SelectedItem = Items[0].ToString();

			int Count = SelectedItem.GetItemCount();

			int NewCount = Count - 1;

			string NewItemDetail = "";

			if (NewCount == 0)
			{
				for (int Index = 1; Index < Items.Count; Index++)
				{
					if (!string.IsNullOrEmpty(Items[Index]))
					{
						NewItemDetail += $"{Items[Index]},";
					}
				}

				OrderDetail.ItemDetail = NewItemDetail;
				OrderDetail.ItemCount -= 1;
			}
			else
			{
				string ReplacedString = SelectedItem.ReplaceNewItemCount(NewCount);

				NewItemDetail += ReplacedString;

				for (int Index = 1; Index < Items.Count - 1; Index++)
				{
					if (!string.IsNullOrEmpty(Items[Index]))
					{
						NewItemDetail += $"{Items[Index]},";
					}
				}

				OrderDetail.ItemDetail = NewItemDetail;
				OrderDetail.ItemCount -= 1;
			}

			UpdateOrder(Order);

			SetCookie(Order);

			return ViewModels.Orders.DecreaseItemResult.Success;
		}
		#endregion

		#region (Generate Id)
		public int GenerateId()
		{
			Random Random = new Random();
			var Number = Random.Next(0, 10000) * 6 ^ 2 + Random.Next(6, 1000000);
			return Number;
		}
		#endregion

		#region (Set Cookie)
		public void SetCookie(DataLayer.Entities.Orders.Order Order)
		{
			ICookieManager.Set(BasketCookieName, Order, new CookieOptions()
			{
				HttpOnly = true,
				Expires = DateTimeOffset.Now.AddDays(7),
				Secure = true
			});
		}
		#endregion

		#region (Update Order)
		public void UpdateOrder(DataLayer.Entities.Orders.Order Order)
		{
			int Sum = Order.OrderDetails.Select(OD => OD.ItemCount * OD.ItemPrice).Sum();

			Order.Sum = Sum;
		}
		#endregion

		#region (Get Order Sum)
		public int GetOrderSumForShow()
		{
			DataLayer.Entities.Orders.Order Order = GetBasket();

			if (Order == null)
			{
				return 0;
			}

			return Order.Sum;
		}
		#endregion
	}
}
