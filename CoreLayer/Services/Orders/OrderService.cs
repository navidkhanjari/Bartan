using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.EntityFrameworkCore;
using CoreLayer.Utilities.Senders;
using CoreLayer.ViewModels.Orders;
using CoreLayer.Utilities;
using CoreLayer.ViewModels.Orders.OrderDetails;
using CoreLayer.ViewModels.Filter;
using CoreLayer.ViewModels.Product.OrderDetails;
using CoreLayer.Software;

namespace CoreLayer.Services.Orders
{
	public class OrderService : IOrderService
	{
		#region (Dependency Injection)
		private readonly DataLayer.Context.ApplicationContext Context;
		private readonly ISmsSender ISmsSender;
		public OrderService(DataLayer.Context.ApplicationContext Context, ISmsSender ISmsSender)
		{
			this.Context = Context;
			this.ISmsSender = ISmsSender;
		}
		#endregion

		#region (Order)
		#region (Get Order)
		#region (Async)
		public async Task<DataLayer.Entities.Orders.Order> GetOrderByIdAsync(int Id)
		{
			try
			{
				DataLayer.Entities.Orders.Order Order = await Context.Orders.Include(O => O.User).Where(O => O.Id == Id).SingleOrDefaultAsync();

				return Order;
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
		public DataLayer.Entities.Orders.Order GetOrderByIdSync(int Id)
		{
			try
			{
				DataLayer.Entities.Orders.Order Order = Context.Orders
					.Include(O => O.OrderDetails)
					.Include(O => O.User).Where(O => O.Id == Id).SingleOrDefault();

				return Order;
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

		#region (Get Order Sum For Show)
		public int GetOrderSumForShowSync(int OrderId)
		{
			try
			{
				DataLayer.Entities.Orders.Order Order = Context.Orders.Where(O => O.Id == OrderId).SingleOrDefault();

				return Order.Sum;
			}
			catch
			{
				#region (Run Time Error)
				return 0;
				#endregion
			}
		}
		#endregion

		#region (Get Orders)
		#region (By Filter)
		#region (Sync)
		public OrderFilterViewModel GetOrdersByFilter(OrderFilterViewModel OrderFilterViewModel)
		{
			var Query = Context.Orders.OrderByDescending(O => O.CreatedDate).AsQueryable();

			if (OrderFilterViewModel.FindAll)
			{
				#region (Find All Orders)
				OrderFilterViewModel.Build(Query.Count()).SetEntities(Query);

				return OrderFilterViewModel;
				#endregion
			}

			#region (Filter)
			#region (User Name)
			if (OrderFilterViewModel.UserName != null)
			{
				DataLayer.Entities.Users.User User = Context.Users.Where(U => U.UserName.ToLower().Trim() == OrderFilterViewModel.UserName.ToLower().Trim()).SingleOrDefault();

				if (User != null)
				{
					Query = Query.Where(O => O.UserId == User.Id);
				}
			}
			#endregion

			#region (Mobile)
			if (OrderFilterViewModel.Mobile != null)
			{
				DataLayer.Entities.Users.User User = Context.Users.Where(U => U.Mobile.ToLower().Trim() == OrderFilterViewModel.Mobile.ToLower().Trim()).SingleOrDefault();

				if (User != null)
				{
					Query = Query.Where(O => O.UserId == User.Id);
				}
			}
			#endregion

			#region (Name)
			if (OrderFilterViewModel.Name != null)
			{
				DataLayer.Entities.Users.User User = Context.Users.Where(U => U.Name.ToLower().Trim() == OrderFilterViewModel.Name.ToLower().Trim()).SingleOrDefault();

				if (User != null)
				{
					Query = Query.Where(O => O.UserId == User.Id);
				}
			}
			#endregion

			#region (Family)
			if (OrderFilterViewModel.Family != null)
			{
				DataLayer.Entities.Users.User User = Context.Users.Where(U => U.Family.ToLower().Trim() == OrderFilterViewModel.Family.ToLower().Trim()).SingleOrDefault();

				if (User != null)
				{
					Query = Query.Where(O => O.UserId == User.Id);
				}
			}
			#endregion

			if (OrderFilterViewModel.OrderId != null)
			{
				Query = Query.Where(O => O.Id == OrderFilterViewModel.OrderId);
			}

			if (OrderFilterViewModel.Finally != null)
			{
				Query = Query.Where(O => O.Finally == OrderFilterViewModel.Finally);
			}

			if (OrderFilterViewModel.Type != null)
			{
				Query = Query.Where(O => O.Type == OrderFilterViewModel.Type);
			}

			try
			{
				if (OrderFilterViewModel.CreatedDateFrom != null)
				{
					PersianCalendar PersianCalendar = new PersianCalendar();

					int Year = OrderFilterViewModel.CreatedDateFrom.Value.Year;
					int Month = OrderFilterViewModel.CreatedDateFrom.Value.Month;
					int Day = OrderFilterViewModel.CreatedDateFrom.Value.Day;

					DateTime CreatedDateFrom = PersianCalendar.ToDateTime(Year, Month, Day, 00, 00, 00, 00);

					Query = Query.Where(O => O.CreatedDate >= CreatedDateFrom);
				}

				if (OrderFilterViewModel.CreatedDateTo != null)
				{
					PersianCalendar PersianCalendar = new PersianCalendar();

					int Year = OrderFilterViewModel.CreatedDateTo.Value.Year;
					int Month = OrderFilterViewModel.CreatedDateTo.Value.Month;
					int Day = OrderFilterViewModel.CreatedDateTo.Value.Day;

					DateTime CreatedDateTo = PersianCalendar.ToDateTime(Year, Month, Day, 23, 59, 59, 59);

					Query = Query.Where(O => O.CreatedDate <= CreatedDateTo);
				}
			}
			catch { }
			#endregion

			OrderFilterViewModel.Build(Query.Count()).SetEntities(Query);

			return OrderFilterViewModel;
		}
		#endregion
		#endregion
		#endregion

		#region (Get User)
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

		#region (Add)
		public async Task<AddOrderResult> AddOrderAsync(AddOrderViewModel AddOrderViewModel)
		{
			try
			{
				DataLayer.Entities.Users.User User = await Context.Users.Where(U => U.UserName == AddOrderViewModel.UserName.Trim()).SingleOrDefaultAsync();

				if (User == null)
				{
					return AddOrderResult.Error;
				}

				#region (Add Order)
				DataLayer.Entities.Orders.Order Order = new DataLayer.Entities.Orders.Order();

				Order.UserId = User.Id;
				Order.Finally = AddOrderViewModel.Finally;
				Order.Type = AddOrderViewModel.Type;
				Order.Sum = AddOrderViewModel.Sum;

				Order.CreatedBy = "ADMIN";
				Order.CreatedDate = DateTime.Now;

				Context.Orders.Add(Order);

				await Context.SaveChangesAsync();
				#endregion

				return AddOrderResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return AddOrderResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Edit)
		public async Task<EditOrderResult> EditOrderAsync(EditOrderViewModel EditOrderViewModel)
		{
			try
			{
				DataLayer.Entities.Users.User User = await Context.Users.Where(U => U.UserName == EditOrderViewModel.UserName.Trim()).SingleOrDefaultAsync();

				if (User == null)
				{
					return EditOrderResult.Error;
				}

				DataLayer.Entities.Orders.Order Order = await GetOrderByIdAsync(EditOrderViewModel.OrderId);

				if (Order == null)
				{
					return EditOrderResult.Error;
				}

				#region (Edit Order)
				Order.UserId = User.Id;
				Order.Finally = EditOrderViewModel.Finally;
				Order.Sum = EditOrderViewModel.Sum;
				Order.Type = EditOrderViewModel.Type;
				Order.TrackingCode = EditOrderViewModel.TrackingCode;
				Order.Modified = true;
				Order.ModifiedBy = "ADMIN";

				Context.Orders.Update(Order);

				await Context.SaveChangesAsync();
				#endregion

				return EditOrderResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return EditOrderResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Delete)
		public async Task<DeleteOrderResult> DeleteOrderAsync(int Id)
		{
			try
			{
				DataLayer.Entities.Orders.Order Order = await GetOrderByIdAsync(Id);

				if (Order == null)
				{
					return DeleteOrderResult.Error;
				}

				List<DataLayer.Entities.Orders.OrderDetail> OrderDetail = await Context.OrderDetails.Where(OD => OD.OrderId == Order.Id).ToListAsync();

				if (OrderDetail.Count > 0)
				{
					return DeleteOrderResult.CanNotRemove;
				}

				#region (Delete Order)
				Context.Orders.Remove(Order);

				await Context.SaveChangesAsync();
				#endregion

				return DeleteOrderResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return DeleteOrderResult.Error;
				#endregion
			}
		}

		public DeleteOrderResult DeleteOrderSync(int Id)
		{
			try
			{
				DataLayer.Entities.Orders.Order Order = GetOrderByIdSync(Id);

				if (Order == null)
				{
					return DeleteOrderResult.Error;
				}

				List<DataLayer.Entities.Orders.OrderDetail> OrderDetail = Context.OrderDetails.Where(OD => OD.OrderId == Order.Id).ToList();

				if (OrderDetail.Count > 0)
				{
					return DeleteOrderResult.CanNotRemove;
				}

				#region (Delete Order)
				Context.Orders.Remove(Order);

				Context.SaveChanges();
				#endregion

				return DeleteOrderResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return DeleteOrderResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Change Order Type)
		public async Task<ChangeOrderTypeResult> ChangeOrderTypeAsync(int Id, DataLayer.Entities.Orders.OrderType Type)
		{
			try
			{
				DataLayer.Entities.Orders.Order Order = await GetOrderByIdAsync(Id);

				if (Order == null)
				{
					return ChangeOrderTypeResult.Error;
				}

				#region (Change Order Type)
				Order.Type = Type;

				Context.Orders.Update(Order);

				await Context.SaveChangesAsync();
				#endregion

				#region (Send Sms)
				string Text1 = $"{Order.User.Name};{Order.Id}";
				string Text2 = $"{Order.User.Name}";

				string Text3 = "";

				if (Order.ShippingType == DataLayer.Entities.Orders.ShippingType.Tipax)
				{
					Text3 = $"{Order.User.Name};تیپاکس;{Order.TrackingCode}";
				}
				else if (Order.ShippingType == DataLayer.Entities.Orders.ShippingType.Post)
				{
					Text3 = $"{Order.User.Name};پست;{Order.TrackingCode}";
				}
				else if (Order.ShippingType == DataLayer.Entities.Orders.ShippingType.Other)
				{
					Text3 = $"{Order.User.Name};فروشگاه;0";
				}

				switch (Order.Type)
				{
					case DataLayer.Entities.Orders.OrderType.Confirmed:
						ISmsSender.SendSms(Text1, Order.User.Mobile, SmsType.SubmitOrder);
						break;
					case DataLayer.Entities.Orders.OrderType.Collecting:
						ISmsSender.SendSms(Text2, Order.User.Mobile, SmsType.OrderPreparation);
						break;
					case DataLayer.Entities.Orders.OrderType.Sending:
						ISmsSender.SendSms(Text3, Order.User.Mobile, SmsType.OrderSent);
						break;
				}
				#endregion

				return ChangeOrderTypeResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return ChangeOrderTypeResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Update Order)
		public bool UpdateOrderSync(int OrderId)
		{
			try
			{
				DataLayer.Entities.Orders.Order Order = GetOrderByIdSync(OrderId);

				if (Order != null)
				{
					int Sum = Context.OrderDetails.Where(OD => OD.OrderId == Order.Id).Select(OD => OD.ItemCount * OD.ItemPrice).Sum();

					Order.Sum = Sum;

					Context.Orders.Update(Order);

					Context.SaveChanges();
				}

				return false;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return false;
				#endregion
			}
		}
		#endregion

		#region (Get Open Order By User Id)
		public DataLayer.Entities.Orders.Order GetOpenOrderByUserIdSync(int UserId)
		{
			try
			{
				DataLayer.Entities.Orders.Order Order = Context.Orders.Where(O => O.UserId == UserId && !O.Finally).SingleOrDefault();

				return Order;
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

		#region (Add Order)
		public bool AddOrderSync(int UserId, out int OrderId)
		{
			try
			{
				DataLayer.Entities.Orders.Order NewOrder = new DataLayer.Entities.Orders.Order();

				NewOrder.Sum = 0;
				NewOrder.Finally = false;
				NewOrder.Type = DataLayer.Entities.Orders.OrderType.WaitConfirmed;
				NewOrder.UserId = UserId;

				NewOrder.CreatedDate = DateTime.Now;
				NewOrder.CreatedBy = "System";

				Context.Orders.Add(NewOrder);
				Context.SaveChanges();

				OrderId = NewOrder.Id;

				return true;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				OrderId = 0;

				return false;
				#endregion
			}
		}
		#endregion

		#region (Add Order Detail To Order)
		public AddOrderDetailToOrderResult AddOrderDetailToOrderSync(int OrderId, int ProductId, ProductInfoViewModel ProductInfoViewModel)
		{
			try
			{
				DataLayer.Entities.Product.Product Product = GetProductByIdSync(ProductId);

				DataLayer.Entities.Product.ProductSub ProductSub = GetProductSubSync(Product.Id, ProductInfoViewModel.ColorName, ProductInfoViewModel.Size);

				if (ProductSub.Count < ProductInfoViewModel.Count)
				{
					return AddOrderDetailToOrderResult.ProductCountUnavailable;
				}

				DataLayer.Entities.Orders.OrderDetail OrderDetail = new DataLayer.Entities.Orders.OrderDetail();

				OrderDetail.OrderId = OrderId;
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

				OrderDetail.CreatedDate = DateTime.Now;
				OrderDetail.CreatedBy = "System";

				Context.OrderDetails.Add(OrderDetail);
				Context.SaveChanges();

				return AddOrderDetailToOrderResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return AddOrderDetailToOrderResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Add Item Count)
		public AddItemCountResult AddItemCount(int OrderDetailId, int ProductId, DataLayer.Entities.Product.ProductSub ProductSub, ProductInfoViewModel ProductInfoViewModel = null)
		{
			try
			{
				DataLayer.Entities.Orders.OrderDetail OrderDetail = Context.OrderDetails.Where(OD => OD.Id == OrderDetailId && OD.ProductId == ProductId).SingleOrDefault();

				if (OrderDetail.ItemCount + ProductInfoViewModel.Count > ProductSub.Count)
				{
					#region (Product Count Is Not Available)
					return AddItemCountResult.ProductCountUnavailable;
					#endregion
				}

				if (ProductInfoViewModel != null)
				{
					OrderDetail.ItemCount = OrderDetail.ItemCount + ProductInfoViewModel.Count;
					OrderDetail.ItemDetail = $"{OrderDetail.ItemDetail}{ProductInfoViewModel.Size}({ProductInfoViewModel.Count}){ProductInfoViewModel.ColorName},";
				}
				else
				{
					OrderDetail.ItemCount = OrderDetail.ItemCount + 1;
					OrderDetail.ItemDetail += OrderDetail.ItemDetail;
				}

				Context.OrderDetails.Update(OrderDetail);
				Context.SaveChanges();

				return AddItemCountResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return AddItemCountResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Get Product By Id)
		public DataLayer.Entities.Product.Product GetProductByIdSync(int ProductId)
		{
			try
			{
				DataLayer.Entities.Product.Product Product = Context.Products.Where(P => P.Id == ProductId).SingleOrDefault();

				return Product;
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

		#region (Get Product Sub By Color Name)
		public DataLayer.Entities.Product.ProductSub GetProductSubSync(int ProductId, string ColorName, DataLayer.Entities.Product.Sizing Size)
		{
			try
			{
				DataLayer.Entities.Product.ProductSub ProductSub = Context.ProductSubs.Where(P => P.ProductId == ProductId && P.ColorName == ColorName && P.Size == Size).SingleOrDefault();

				return ProductSub;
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

		#region (Get Order Detail By OrderId And ProductId)
		public DataLayer.Entities.Orders.OrderDetail GetOrderDetailByOrderIdAndProductIdSync(int OrderId, int ProductId)
		{
			try
			{
				DataLayer.Entities.Orders.OrderDetail OrderDetail = Context.OrderDetails.Where(OD => OD.OrderId == OrderId && OD.ProductId == ProductId).SingleOrDefault();

				return OrderDetail;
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

		#region (Add Item To Basket)
		public AddItemToBasketResult AddItemToBasketSync(string UserName, int ProductId, ProductInfoViewModel ProductInfoViewModel)
		{
			try
			{
				#region (Find Product)
				DataLayer.Entities.Product.Product Product = GetProductByIdSync(ProductId);

				if (Product == null)
				{
					return AddItemToBasketResult.Error;
				}

				#region (Find Current Product Sub)
				DataLayer.Entities.Product.ProductSub CurrentProductSub = GetProductSubSync(Product.Id, ProductInfoViewModel.ColorName, ProductInfoViewModel.Size);

				if (CurrentProductSub == null)
				{
					return AddItemToBasketResult.Error;
				}
				#endregion
				#endregion

				#region (Find Current User)
				DataLayer.Entities.Users.User CurrentUser = GetUserByUserNameSync(UserName);

				if (CurrentUser == null)
				{
					return AddItemToBasketResult.Error;
				}
				#endregion

				#region (Find Open Order)
				DataLayer.Entities.Orders.Order OpenOrder = GetOpenOrderByUserIdSync(CurrentUser.Id);

				if (OpenOrder == null)
				{
					#region (User Have Not Open Order)
					#region (Add New Order)
					int OrderId;

					if (AddOrderSync(CurrentUser.Id, out OrderId))
					{
						#region (Add Order Detail)
						AddOrderDetailToOrderResult Result = AddOrderDetailToOrderSync(OrderId, Product.Id, ProductInfoViewModel);

						switch (Result)
						{
							#region (Result)
							case AddOrderDetailToOrderResult.Success:
								UpdateOrderSync(OrderId);
								return AddItemToBasketResult.Success;

							case AddOrderDetailToOrderResult.Error:
								return AddItemToBasketResult.Error;

							case AddOrderDetailToOrderResult.ProductCountUnavailable:
								return AddItemToBasketResult.ProductCountUnavailable;
								#endregion
						}
						#endregion
					}

					return AddItemToBasketResult.Error;
					#endregion
					#endregion
				}
				else
				{
					#region (User Have Open Order)
					DataLayer.Entities.Orders.OrderDetail OrderDetail = GetOrderDetailByOrderIdAndProductIdSync(OpenOrder.Id, Product.Id);

					if (OrderDetail == null)
					{
						#region (Add New Order Detail)
						AddOrderDetailToOrderResult Result = AddOrderDetailToOrderSync(OpenOrder.Id, Product.Id, ProductInfoViewModel);

						switch (Result)
						{
							#region (Result)
							case AddOrderDetailToOrderResult.Success:
								UpdateOrderSync(OpenOrder.Id);
								return AddItemToBasketResult.Success;

							case AddOrderDetailToOrderResult.Error:
								return AddItemToBasketResult.Error;

							case AddOrderDetailToOrderResult.ProductCountUnavailable:
								return AddItemToBasketResult.ProductCountUnavailable;
								#endregion
						}

						return AddItemToBasketResult.Error;
						#endregion
					}
					else
					{
						#region (Add Item Count)
						AddItemCountResult Result = AddItemCount(OrderDetail.Id, Product.Id, CurrentProductSub, ProductInfoViewModel);

						switch (Result)
						{
							#region (Result)
							case AddItemCountResult.Success:
								UpdateOrderSync(OpenOrder.Id);
								return AddItemToBasketResult.Success;

							case AddItemCountResult.Error:
								return AddItemToBasketResult.Error;

							case AddItemCountResult.ProductCountUnavailable:
								return AddItemToBasketResult.ProductCountUnavailable;
								#endregion
						}
						#endregion

						return AddItemToBasketResult.Error;
					}
					#endregion
				}
				#endregion
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return AddItemToBasketResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Get Orders List By User Name)
		public async Task<List<DataLayer.Entities.Orders.Order>> GetOrdersListByUserNameAsync(string UserName)
		{
			try
			{
				#region (Find User)
				DataLayer.Entities.Users.User User = await GetUserByUserNameAsync(UserName);

				if (User == null)
				{
					return null;
				}
				#endregion

				#region (Find Orders)
				List<DataLayer.Entities.Orders.Order> Orders = await Context.Orders.Where(O => O.UserId == User.Id).ToListAsync();

				return Orders;
				#endregion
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

		#region (Get Checkout Detail View Model)
		public CheckoutsDetailViewModel GetCheckoutsDetailViewModelSync(string UserName)
		{
			try
			{
				DataLayer.Entities.Users.User User = GetUserByUserNameSync(UserName);
				if (User == null)
				{
					return null;
				}

				DataLayer.Entities.Orders.Order Order = Context.Orders
					.Include(O => O.User).Where(O => !O.Finally && O.UserId == User.Id).SingleOrDefault();

				DataLayer.Entities.Users.Address Address = Context.Addresses
					.Where(A => A.UserId == Order.UserId && A.Active).SingleOrDefault();


				CheckoutsDetailViewModel CheckoutsDetailViewModel = new CheckoutsDetailViewModel();

				CheckoutsDetailViewModel.OrderId = Order.Id;
				CheckoutsDetailViewModel.FullName = $"{Order.User.Name} {Order.User.Family}";
				CheckoutsDetailViewModel.ActiveAddress = false;
				CheckoutsDetailViewModel.UseDiscountCode = false;
				CheckoutsDetailViewModel.Sum = Order.Sum;

				CheckoutsDetailViewModel.ActiveAddress = false;
				CheckoutsDetailViewModel.UseDiscountCode = false;

				if (Order.UseDiscoutCode)
				{
					CheckoutsDetailViewModel.UseDiscountCode = true;
					CheckoutsDetailViewModel.OffPrice = Order.OffPrice;
					CheckoutsDetailViewModel.SumAndOffPrice = Order.Sum + Order.OffPrice;
				}

				if (Address != null)
				{
					CheckoutsDetailViewModel.ActiveAddress = true;

					CheckoutsDetailViewModel.Shire = Address.Shire;
					CheckoutsDetailViewModel.City = Address.City;
					CheckoutsDetailViewModel.Detail = Address.Detail;
					CheckoutsDetailViewModel.Mobile = Address.Mobile;
					CheckoutsDetailViewModel.PostalCode = Address.PostalCode;
				}

				return CheckoutsDetailViewModel;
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

		#region (Match Basket)
		public async Task<bool> MatchBasketAsync(int UserId, DataLayer.Entities.Orders.Order Order)
		{
			try
			{
				if (Order == null || Order != null && Order.OrderDetails.Count <= 0)
				{
					return false;
				}

				foreach (var OrderDetail in Order.OrderDetails)
				{
					#region (Find Open Order)
					DataLayer.Entities.Orders.Order OpenOrder = GetOpenOrderByUserIdSync(UserId);
					#endregion

					if (OpenOrder == null)
					{
						#region (User Not Have Open Order)
						int OrderId;

						if (AddOrderSync(UserId, out OrderId))
						{
							#region (Add Order Detail)
							await AddOrderDetailFromBasketAsync(OrderDetail, OrderId);
							#endregion
						}
						#endregion
					}
					else
					{
						#region (User Have Open Order)
						DataLayer.Entities.Orders.OrderDetail ExistOrderDetail = GetOrderDetailByOrderIdAndProductIdSync(OpenOrder.Id, OrderDetail.ProductId);

						if (ExistOrderDetail == null)
						{
							#region (Add New Order Detail)
							await AddOrderDetailFromBasketAsync(OrderDetail, OpenOrder.Id);
							#endregion
						}
						else
						{
							#region (Add Count)
							await AddOrderDetailFromBasketAsync(OrderDetail, OpenOrder.Id, ExistOrderDetail.Id);
							#endregion
						}
						#endregion
					}
				}

				return true;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return false;
				#endregion
			}
		}
		#endregion

		#region (Track Order)
		public async Task<TrackOrderResult> TrackOrderAsync(int OrderId)
		{
			try
			{
				DataLayer.Entities.Orders.Order Order = await Context.Orders
					.Where(O => O.Id == OrderId)
					.SingleOrDefaultAsync();

				if (Order == null)
				{
					return TrackOrderResult.NotFound;
				}
				else if (!Order.Finally)
				{
					return TrackOrderResult.NotPay;
				}

				switch (Order.Type)
				{
					#region (Result)
					case DataLayer.Entities.Orders.OrderType.WaitConfirmed:
						return TrackOrderResult.WaitConfirmed;
					case DataLayer.Entities.Orders.OrderType.Confirmed:
						return TrackOrderResult.Confirmed;
					case DataLayer.Entities.Orders.OrderType.Collecting:
						return TrackOrderResult.Collecting;
					case DataLayer.Entities.Orders.OrderType.Sending:
						return TrackOrderResult.Sending;
					case DataLayer.Entities.Orders.OrderType.Sent:
						return TrackOrderResult.Sent;
					case DataLayer.Entities.Orders.OrderType.Returned:
						return TrackOrderResult.Returned;
						#endregion
				}

				return TrackOrderResult.Error;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return TrackOrderResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Get Orders Pdf ViewModel)
		public OrdersPdfViewModel GetOrdersPdfViewModelSync(int OrderId)
		{
			try
			{
				DataLayer.Entities.Orders.Order Order = GetOrderByIdSync(OrderId);

				if (Order == null)
				{
					return null;
				}


				OrdersPdfViewModel OrdersPdfViewModel = new OrdersPdfViewModel()
				{
					OrderId = Order.Id,
					CreatedDate = Order.CreatedDate,
					OffPrice = Order.OffPrice,
					OrderSum = Order.Sum,
					SetupTheDocument = DateTime.Now,
					Name = Order.User.Name,
					Family = Order.User.Family,
					Mobile = Order.User.Mobile,
					OrderDetails = new List<OrderDetailsViewModel>(),
				};

				List<DataLayer.Entities.Orders.OrderDetail> OrderDetails = Order.OrderDetails.ToList();

				if (OrderDetails == null)
				{
					return null;
				}

				for (int Index = 0; Index < OrderDetails.Count; Index++)
				{
					OrderDetailsViewModel OrderDetailsViewModel = new OrderDetailsViewModel()
					{
						ItemCount = OrderDetails[Index].ItemCount,
						ItemName = OrderDetails[Index].ItemName,
						ItemSumPrice = OrderDetails[Index].ItemPrice * OrderDetails[Index].ItemCount,
						ItemPrice = OrderDetails[Index].ItemPrice,
					};

					OrdersPdfViewModel.OrderDetails.Add(OrderDetailsViewModel);
				}

				return OrdersPdfViewModel;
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

		#region (Update Order)
		public async Task<bool> UpdateOrderAsync(DataLayer.Entities.Orders.Order Order)
		{
			try
			{
				Context.Orders.Update(Order);
				await Context.SaveChangesAsync();
				return true;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return false;
				#endregion
			}
		}
		#endregion
		#endregion

		#region (Order Details)
		#region (Get Order Detail)
		#region (Async)
		public async Task<DataLayer.Entities.Orders.OrderDetail> GetOrderDetailByIdAsync(int Id)
		{
			try
			{
				DataLayer.Entities.Orders.OrderDetail OrderDetail = await Context.OrderDetails.Where(OD => OD.Id == Id).SingleOrDefaultAsync();

				return OrderDetail;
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
		public DataLayer.Entities.Orders.OrderDetail GetOrderDetailByIdSync(int Id)
		{
			try
			{
				DataLayer.Entities.Orders.OrderDetail OrderDetail = Context.OrderDetails.Where(OD => OD.Id == Id).SingleOrDefault();

				return OrderDetail;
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

		#region (Get Basket For Show)
		public List<DataLayer.Entities.Orders.OrderDetail> GetBasketForShowSync(string UserName)
		{
			try
			{
				DataLayer.Entities.Users.User User = GetUserByUserNameSync(UserName);

				if (User == null)
				{
					return null;
				}

				DataLayer.Entities.Orders.Order Order = GetOpenOrderByUserIdSync(User.Id);

				if (Order == null)
				{
					return null;
				}

				List<DataLayer.Entities.Orders.OrderDetail> OrderDetails = Context.OrderDetails.Include(OD => OD.Product).Where(OD => OD.OrderId == Order.Id).ToList();

				return OrderDetails;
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

		#region (Get Order Details By Order Id)
		public async Task<List<DataLayer.Entities.Orders.OrderDetail>> GetOrderDetailsByOrderIdAsync(int OrderId)
		{
			try
			{
				#region (Find Order)
				DataLayer.Entities.Orders.Order Order = await Context.Orders.Where(O => O.Id == OrderId).SingleOrDefaultAsync();

				if (Order == null)
				{
					return null;
				}
				#endregion

				#region (Find Order Details)
				List<DataLayer.Entities.Orders.OrderDetail> OrderDetails = await Context.OrderDetails.Where(OD => OD.OrderId == Order.Id).ToListAsync();

				return OrderDetails;
				#endregion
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
		public async Task<AddOrderDetailResult> AddOrderDetailAsync(AddOrderDetailViewModel AddOrderDetailViewModel)
		{
			try
			{
				#region (Find Order)
				DataLayer.Entities.Orders.Order Order = await GetOrderByIdAsync(AddOrderDetailViewModel.OrderId);

				if (Order == null)
				{
					return AddOrderDetailResult.Error;
				}
				#endregion

				#region (Find Product)
				DataLayer.Entities.Product.Product Product = await Context.Products.Where(P => P.Code == AddOrderDetailViewModel.ItemCode.Trim()).SingleOrDefaultAsync();

				if (Product == null)
				{
					return AddOrderDetailResult.ProductNotFound;
				}
				#endregion

				#region (Add Order Detail)
				DataLayer.Entities.Orders.OrderDetail OrderDetail = new DataLayer.Entities.Orders.OrderDetail();

				OrderDetail.OrderId = Order.Id;
				OrderDetail.ProductId = Product.Id;

				OrderDetail.ItemCount = AddOrderDetailViewModel.ItemCount;
				OrderDetail.ItemCode = Product.Code.Trim();
				OrderDetail.ItemDetail = AddOrderDetailViewModel.ItemDetail;
				OrderDetail.ItemColorName = AddOrderDetailViewModel.ItemColorName.Trim();
				OrderDetail.ItemPrice = AddOrderDetailViewModel.ItemPrice;
				OrderDetail.ItemName = Product.Title.Trim();
				OrderDetail.ItemSlug = Product.Slug;
				OrderDetail.ItemImageName = Product.ImageName;

				OrderDetail.CreatedBy = "ADMIN";
				OrderDetail.CreatedDate = DateTime.Now;
				#endregion

				Context.OrderDetails.Add(OrderDetail);

				await Context.SaveChangesAsync();

				return AddOrderDetailResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return AddOrderDetailResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Edit)
		public async Task<EditOrderDetailResult> EditOrderDetailAsync(EditOrderDetailViewModel EditOrderDetailViewModel)
		{
			try
			{
				#region (Find Order Detail)
				DataLayer.Entities.Orders.OrderDetail OrderDetail = await GetOrderDetailByIdAsync(EditOrderDetailViewModel.Id);

				if (OrderDetail == null)
				{
					return EditOrderDetailResult.Error;
				}
				#endregion

				#region (Find Product)
				DataLayer.Entities.Product.Product Product = await Context.Products.Where(P => P.Code == EditOrderDetailViewModel.ItemCode.Trim()).SingleOrDefaultAsync();

				if (Product == null)
				{
					return EditOrderDetailResult.ProductNotFound;
				}
				#endregion

				#region (Edit Order Detail)
				OrderDetail.ProductId = Product.Id;
				OrderDetail.ItemCount = EditOrderDetailViewModel.ItemCount;
				OrderDetail.ItemCode = EditOrderDetailViewModel.ItemCode.Trim();
				OrderDetail.ItemDetail = EditOrderDetailViewModel.ItemDetail;
				OrderDetail.ItemColorName = EditOrderDetailViewModel.ItemColorName.Trim();
				OrderDetail.ItemPrice = EditOrderDetailViewModel.ItemPrice;
				OrderDetail.ItemName = Product.Title;
				OrderDetail.ItemSlug = Product.Slug;
				OrderDetail.ItemImageName = Product.ImageName;

				OrderDetail.Modified = true;
				OrderDetail.ModifiedBy = "ADMIN";
				#endregion

				Context.OrderDetails.Update(OrderDetail);

				await Context.SaveChangesAsync();

				return EditOrderDetailResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return EditOrderDetailResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Delete)
		#region (Async)
		public async Task<DeleteOrderDetailResult> DeleteOrderDetailAsync(int Id)
		{
			try
			{
				#region (Find Order Detail)
				DataLayer.Entities.Orders.OrderDetail OrderDetail = GetOrderDetailByIdSync(Id);

				if (OrderDetail == null)
				{
					return DeleteOrderDetailResult.Error;
				}
				#endregion

				Context.OrderDetails.Remove(OrderDetail);

				await Context.SaveChangesAsync();

				return DeleteOrderDetailResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return DeleteOrderDetailResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Sync)
		public DeleteOrderDetailResult DeleteOrderDetailSync(int Id)
		{
			try
			{
				#region (Find Order Detail)
				DataLayer.Entities.Orders.OrderDetail OrderDetail = GetOrderDetailByIdSync(Id);

				if (OrderDetail == null)
				{
					return DeleteOrderDetailResult.Error;
				}
				#endregion

				Context.OrderDetails.Remove(OrderDetail);

				Context.SaveChanges();

				return DeleteOrderDetailResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return DeleteOrderDetailResult.Error;
				#endregion
			}
		}
		#endregion
		#endregion

		#region (Increase Item)
		public IncreaseItemResult IncreaseItemSync(int OrderId, int OrderDetailId)
		{
			try
			{
				#region (Find Order)
				DataLayer.Entities.Orders.Order Order = GetOrderByIdSync(OrderId);

				if (Order == null || Order != null && Order.Finally)
				{
					return IncreaseItemResult.Error;
				}
				#endregion

				#region (Find Order Detail)
				DataLayer.Entities.Orders.OrderDetail OrderDetail = Context.OrderDetails.Where(OD => OD.OrderId == Order.Id && OD.Id == OrderDetailId).SingleOrDefault();

				if (OrderDetail == null)
				{
					return IncreaseItemResult.Error;
				}
				#endregion

				#region (Product Count Unavailable)
				if (OrderDetail.ItemCount + 1 > OrderDetail.ItemCount)
				{
					return IncreaseItemResult.ProductCountUnavailable;
				}
				#endregion

				#region (Item Detail Rules)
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
				#endregion

				OrderDetail.ItemDetail = NewItemDetail;
				OrderDetail.ItemCount += 1;

				Context.OrderDetails.Update(OrderDetail);
				Context.SaveChanges();

				UpdateOrderSync(Order.Id);

				return IncreaseItemResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return IncreaseItemResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Decrease Item)
		public DecreaseItemResult DecreaseItemSync(int OrderId, int OrderDetailId)
		{
			try
			{
				#region (Find Order)
				DataLayer.Entities.Orders.Order Order = GetOrderByIdSync(OrderId);

				if (Order == null || Order != null && Order.Finally)
				{
					return DecreaseItemResult.Error;
				}
				#endregion

				#region (Find Order Detail)
				DataLayer.Entities.Orders.OrderDetail OrderDetail = Context.OrderDetails.Where(OD => OD.OrderId == Order.Id && OD.Id == OrderDetailId).SingleOrDefault();

				if (OrderDetail == null)
				{
					return DecreaseItemResult.Error;
				}
				#endregion

				if (OrderDetail.ItemCount == 1)
				{
					if (DeleteOrderDetailSync(OrderDetail.Id) == DeleteOrderDetailResult.Success)
					{
						UpdateOrderSync(Order.Id);

						return DecreaseItemResult.Success;
					}

					return DecreaseItemResult.Error;
				}

				#region (Item Detail Rules)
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
				#endregion

				Context.OrderDetails.Update(OrderDetail);
				Context.SaveChanges();

				UpdateOrderSync(Order.Id);

				return DecreaseItemResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return DecreaseItemResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Add Order Detail From Basket)
		public async Task<bool> AddOrderDetailFromBasketAsync(DataLayer.Entities.Orders.OrderDetail OrderDetail, int? OrderId = null, int? OrderDetailId = null)
		{
			try
			{
				if (OrderDetailId == null)
				{
					#region (Order Detail Is Not Exist)
					DataLayer.Entities.Orders.OrderDetail NewOrderDetails = new DataLayer.Entities.Orders.OrderDetail();

					NewOrderDetails.OrderId = (int)OrderId;
					NewOrderDetails.ProductId = OrderDetail.ProductId;
					NewOrderDetails.ItemCode = OrderDetail.ItemCode;
					NewOrderDetails.ItemColorName = OrderDetail.ItemColorName;
					NewOrderDetails.ItemCount = OrderDetail.ItemCount;
					NewOrderDetails.ItemDetail = OrderDetail.ItemDetail;
					NewOrderDetails.ItemImageName = OrderDetail.ItemImageName;
					NewOrderDetails.ItemPrice = OrderDetail.ItemPrice;
					NewOrderDetails.ItemName = OrderDetail.ItemName;
					NewOrderDetails.ItemSlug = OrderDetail.ItemSlug;

					NewOrderDetails.CreatedDate = OrderDetail.CreatedDate;
					NewOrderDetails.CreatedBy = OrderDetail.CreatedBy;

					Context.OrderDetails.Add(NewOrderDetails);
					#endregion
				}
				else
				{
					#region (Order Detail Exist)
					DataLayer.Entities.Orders.OrderDetail ExistOrderDetail = GetOrderDetailByIdSync((int)OrderDetailId);

					ExistOrderDetail.ItemCount += OrderDetail.ItemCount;
					ExistOrderDetail.ItemDetail += OrderDetail.ItemDetail;

					Context.OrderDetails.Update(ExistOrderDetail);
					#endregion
				}

				await Context.SaveChangesAsync();

				UpdateOrderSync((int)OrderId);

				return true;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return false;
				#endregion
			}
		}
		#endregion
		#endregion
	}
}
