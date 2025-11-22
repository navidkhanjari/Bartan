using CoreLayer.Utilities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace CoreLayer.Services.Discount
{
	public class DiscountService : IDiscountService
	{
		#region (Dependency Injection)
		private readonly DataLayer.Context.ApplicationContext Context;
		public DiscountService(DataLayer.Context.ApplicationContext Context)
		{
			this.Context = Context;
		}
		#endregion

		#region (Get Discount)
		#region (By Id)
		#region (Async)
		public async Task<DataLayer.Entities.Users.Discount> GetDiscountByIdAsync(int Id)
		{
			try
			{
				DataLayer.Entities.Users.Discount Discount = await Context.Discounts.Where(D => D.Id == Id).SingleOrDefaultAsync();

				return Discount;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}
		#endregion

		#region (Sync)
		public DataLayer.Entities.Users.Discount GetDiscountByIdSync(int Id)
		{
			try
			{
				DataLayer.Entities.Users.Discount Discount = Context.Discounts.Where(D => D.Id == Id).SingleOrDefault();

				return Discount;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}
		#endregion
		#endregion

		#region (By Code)
		public async Task<DataLayer.Entities.Users.Discount> GetDiscountByCodeAsync(string Code)
		{
			try
			{
				DataLayer.Entities.Users.Discount Discount = await Context.Discounts.Where(D => D.Code == Code).SingleOrDefaultAsync();

				return Discount;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}
		#endregion
		#endregion

		#region (Get Discounts)
		#region (By Filter)
		public ViewModels.Filter.DiscountFilterViewModel GetDiscountsByFilter(ViewModels.Filter.DiscountFilterViewModel DiscountFilterViewModel)
		{
			var Query = Context.Discounts.OrderByDescending(O => O.CreatedDate).AsQueryable();

			if (DiscountFilterViewModel.FindAll)
			{
				#region (Find All Discounts)
				DiscountFilterViewModel.Build(Query.Count()).SetEntities(Query);

				return DiscountFilterViewModel;
				#endregion
			}

			#region (Filter)
			if (DiscountFilterViewModel.Code != null)
			{
				Query = Query.Where(D => D.Code == DiscountFilterViewModel.Code.Trim());
			}
			#endregion

			DiscountFilterViewModel.Build(Query.Count()).SetEntities(Query);

			return DiscountFilterViewModel;

		}
		#endregion
		#endregion

		#region (Add)
		public async Task<ViewModels.Discount.AddDiscountResult> AddDiscountAsync(ViewModels.Discount.AddDiscountViewModel AddDiscountViewModel)
		{
			try
			{
				DataLayer.Entities.Users.Discount CodeExist = await GetDiscountByCodeAsync(AddDiscountViewModel.Code.Trim());

				if (CodeExist != null)
				{
					return ViewModels.Discount.AddDiscountResult.CodeIsExist;
				}

				#region (Add Discount)
				DataLayer.Entities.Users.Discount Discount = new DataLayer.Entities.Users.Discount();

				Discount.Code = AddDiscountViewModel.Code.Trim();
				Discount.Percent = AddDiscountViewModel.Percent;
				Discount.UsableCount = AddDiscountViewModel.UsableCount;
				Discount.MaximumPrice = AddDiscountViewModel.MaximumPrice;
				Discount.MinimumPrice = AddDiscountViewModel.MinimumPrice;

				if (AddDiscountViewModel.StartDate != null)
				{
					PersianCalendar PersianCalendar = new PersianCalendar();

					int Year = AddDiscountViewModel.StartDate.Value.Year;
					int Month = AddDiscountViewModel.StartDate.Value.Month;
					int Day = AddDiscountViewModel.StartDate.Value.Day;

					DateTime StartDate = PersianCalendar.ToDateTime(Year, Month, Day, 00, 00, 00, 00);

					Discount.StartDate = StartDate;
				}
				else if (AddDiscountViewModel.StartDateString != null)
				{
					#region (Fix Bug In Shmasi Calendar)
					if (AddDiscountViewModel.StartDateString.ToDateTime() != null)
					{
						DateTime StartDate = (DateTime)AddDiscountViewModel.StartDateString.ToDateTime();

						Discount.StartDate = StartDate;
					}
					#endregion
				}

				if (AddDiscountViewModel.FinishDate != null)
				{
					PersianCalendar PersianCalendar = new PersianCalendar();

					int Year = AddDiscountViewModel.FinishDate.Value.Year;
					int Month = AddDiscountViewModel.FinishDate.Value.Month;
					int Day = AddDiscountViewModel.FinishDate.Value.Day;

					DateTime FinishDate = PersianCalendar.ToDateTime(Year, Month, Day, 23, 59, 59, 59);

					Discount.FinishDate = FinishDate;
				}
				else if (AddDiscountViewModel.FinishDateString != null)
				{
					#region (Fix Bug In Shmasi Calendar)
					if (AddDiscountViewModel.FinishDateString.ToDateTime() != null)
					{
						DateTime FinishDate = (DateTime)AddDiscountViewModel.FinishDateString.ToDateTime();

						Discount.FinishDate = FinishDate;
					}
					#endregion
				}

				Discount.CreatedDate = DateTime.Now;
				Discount.CreatedBy = "ADMIN";

				Context.Discounts.Add(Discount);

				await Context.SaveChangesAsync();
				#endregion

				return ViewModels.Discount.AddDiscountResult.Success;

			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return ViewModels.Discount.AddDiscountResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Edit)
		public async Task<ViewModels.Discount.EditDiscountResult> EditDiscountAsync(ViewModels.Discount.EditDiscountViewModel EditDiscountViewModel)
		{
			try
			{
				DataLayer.Entities.Users.Discount Discount = await GetDiscountByIdAsync(EditDiscountViewModel.Id);

				if (Discount == null)
				{
					return ViewModels.Discount.EditDiscountResult.Error;
				}

				DataLayer.Entities.Users.Discount CodeExist = await GetDiscountByCodeAsync(EditDiscountViewModel.Code.Trim());

				if (CodeExist != null && CodeExist.Id != Discount.Id)
				{
					return ViewModels.Discount.EditDiscountResult.CodeIsExist;
				}

				#region (Edit Discount)
				Discount.Code = EditDiscountViewModel.Code.Trim();
				Discount.Percent = EditDiscountViewModel.Percent;
				Discount.UsableCount = EditDiscountViewModel.UsableCount;
				Discount.MaximumPrice = EditDiscountViewModel.MaximumPrice;
				Discount.MinimumPrice = EditDiscountViewModel.MinimumPrice;

				if (EditDiscountViewModel.StartDate != null)
				{
					PersianCalendar PersianCalendar = new PersianCalendar();

					int Year = EditDiscountViewModel.StartDate.Value.Year;
					int Month = EditDiscountViewModel.StartDate.Value.Month;
					int Day = EditDiscountViewModel.StartDate.Value.Day;

					DateTime StartDate = PersianCalendar.ToDateTime(Year, Month, Day, 00, 00, 00, 00);

					Discount.StartDate = StartDate;
				}
				else if (EditDiscountViewModel.StartDateString != null)
				{
					#region (Fix Bug In Shmasi Calendar)
					if (EditDiscountViewModel.StartDateString.ToDateTime() != null)
					{
						DateTime StartDate = (DateTime)EditDiscountViewModel.StartDateString.ToDateTime();

						Discount.StartDate = StartDate;
					}
					#endregion
				}

				if (EditDiscountViewModel.FinishDate != null)
				{
					PersianCalendar PersianCalendar = new PersianCalendar();

					int Year = EditDiscountViewModel.FinishDate.Value.Year;
					int Month = EditDiscountViewModel.FinishDate.Value.Month;
					int Day = EditDiscountViewModel.FinishDate.Value.Day;

					DateTime FinishDate = PersianCalendar.ToDateTime(Year, Month, Day, 23, 59, 59, 59);

					Discount.FinishDate = FinishDate;
				}
				else if (EditDiscountViewModel.FinishDateString != null)
				{
					#region (Fix Bug In Shmasi Calendar)
					if (EditDiscountViewModel.FinishDateString.ToDateTime() != null)
					{
						DateTime FinishDate = (DateTime)EditDiscountViewModel.FinishDateString.ToDateTime();

						Discount.FinishDate = FinishDate;
					}
					#endregion
				}

				Discount.Modified = true;
				Discount.ModifiedBy = "ADMIN";

				Context.Discounts.Update(Discount);

				await Context.SaveChangesAsync();
				#endregion

				return ViewModels.Discount.EditDiscountResult.Success;

			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return ViewModels.Discount.EditDiscountResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Delete)
		public async Task<ViewModels.Discount.DeleteDiscountResult> DeleteDiscountAsync(int Id)
		{
			try
			{
				DataLayer.Entities.Users.Discount Discount = await GetDiscountByIdAsync(Id);

				if (Discount == null)
				{
					return ViewModels.Discount.DeleteDiscountResult.Error;
				}

				bool UserDiscount = Context.UserDiscounts.Any(UD => UD.DiscountId == Discount.Id);

				if (UserDiscount)
				{
					return ViewModels.Discount.DeleteDiscountResult.CanNotRemove;
				}

				Context.Discounts.Remove(Discount);

				await Context.SaveChangesAsync();

				return ViewModels.Discount.DeleteDiscountResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return ViewModels.Discount.DeleteDiscountResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Apply Discount)
		public async Task<ViewModels.Discount.ApplyDiscountCodeResult> ApplyDiscountCodeAsync(ViewModels.Discount.ApplyDiscountCodeViewModel ApplyDiscountCodeViewModel)
		{
			try
			{
				#region (Find Discount)
				DataLayer.Entities.Users.Discount Discount = await GetDiscountByCodeAsync(ApplyDiscountCodeViewModel.DiscountCode.Trim());

				if (Discount == null)
				{
					return ViewModels.Discount.ApplyDiscountCodeResult.NotExist;
				}
				#endregion

				#region (Find User)
				DataLayer.Entities.Users.User User = await Context.Users
					.Where(U => U.UserName == ApplyDiscountCodeViewModel.UserName).SingleOrDefaultAsync();

				if (User == null)
				{
					return ViewModels.Discount.ApplyDiscountCodeResult.Error;
				}
				#endregion

				#region (Find Order)
				DataLayer.Entities.Orders.Order Order = await Context.Orders
					.Where(O => O.Id == ApplyDiscountCodeViewModel.OrderId && O.UserId == User.Id && !O.Finally).SingleOrDefaultAsync();

				if (Order == null)
				{
					return ViewModels.Discount.ApplyDiscountCodeResult.Error;
				}
				#endregion

				#region (Find User Discount)
				DataLayer.Entities.Users.UserDiscount UserDiscount = await Context.UserDiscounts
					.Where(UD => UD.DiscountId == Discount.Id && UD.UserId == User.Id).SingleOrDefaultAsync();

				if (UserDiscount != null)
				{
					return ViewModels.Discount.ApplyDiscountCodeResult.UsedByCurrentUser;
				}
				#endregion

				if (Order.UseDiscoutCode)
				{
					return ViewModels.Discount.ApplyDiscountCodeResult.UseDiscountBefore;
				}

				if (Discount.UsableCount != null && Discount.UsableCount == 0)
				{
					return ViewModels.Discount.ApplyDiscountCodeResult.FinishUsableCount;
				}

				if (Discount.StartDate != null && Discount.StartDate > DateTime.Now)
				{
					return ViewModels.Discount.ApplyDiscountCodeResult.UsageDateHasNotStarted;
				}

				if (Discount.FinishDate != null && Discount.FinishDate < DateTime.Now)
				{
					return ViewModels.Discount.ApplyDiscountCodeResult.UsageDateFinished;
				}

				if (Discount.MinimumPrice != null && Discount.MinimumPrice > Order.Sum)
				{
					return ViewModels.Discount.ApplyDiscountCodeResult.MinimumPriceError;
				}

				int Percent = Order.Sum * Discount.Percent / 100;

				// Discount Code Has Maximum Price Deduction For Order
				if (Discount.MaximumPrice != null && Percent > Discount.MaximumPrice)
				{
					Order.Sum = Order.Sum - (int)Discount.MaximumPrice;
					Order.UseDiscoutCode = true;
					Order.OffPrice = (int)Discount.MaximumPrice;
				}
				else
				{
					Order.Sum = Order.Sum - Percent;
					Order.UseDiscoutCode = true;
					Order.OffPrice = Percent;
				}

				Context.Orders.Update(Order);

				if (Discount.UsableCount != null)
				{
					Discount.UsableCount -= 1;
				}

				Context.Discounts.Update(Discount);

				#region (Add User Dicsount Record)
				DataLayer.Entities.Users.UserDiscount NewUserDiscount = new DataLayer.Entities.Users.UserDiscount();

				NewUserDiscount.UserId = User.Id;
				NewUserDiscount.DiscountId = Discount.Id;

				NewUserDiscount.CreatedDate = DateTime.Now;
				NewUserDiscount.CreatedBy = "SYSTEM";

				Context.UserDiscounts.Add(NewUserDiscount);
				#endregion

				await Context.SaveChangesAsync();

				return ViewModels.Discount.ApplyDiscountCodeResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return ViewModels.Discount.ApplyDiscountCodeResult.Error;
				#endregion
			}
		}
		#endregion
	}
}
