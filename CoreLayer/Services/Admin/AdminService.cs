using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CoreLayer.Services.Admin
{
	public class AdminService : IAdminService
	{
		private readonly DataLayer.Context.ApplicationContext Context;
		public AdminService(DataLayer.Context.ApplicationContext Context)
		{
			this.Context = Context;
		}

		public async Task<ViewModels.Admin.StatisticsViewModel> GetStatisticsWebsiteAsync()
		{
			try
			{
				int UsersCount = await Context.Users.CountAsync();
				int OrdersCount = await Context.Orders.Where(O => O.Finally).CountAsync();
				int TotalOrdersSum = await Context.Orders.Where(O => O.Finally).SumAsync(O => O.Sum);

				return new ViewModels.Admin.StatisticsViewModel
				{
					UsersCount = UsersCount,
					OrdersCount = OrdersCount,
					TotalOrdersSum = TotalOrdersSum
				};
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}

		public async Task<int> GetTotalSaleTodayAsync()
		{
			try
			{
				int TotalSaleToday = await Context.Orders
					.Where(O => O.Finally && O.CreatedDate.Day == DateTime.Now.Day)
					.SumAsync(O => O.Sum);

				return TotalSaleToday;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return 0;
				#endregion
			}
		}

		public async Task<int> GetTotalSaleInTheMonthAsync()
		{
			try
			{
				int TotalSaleToday = await Context.Orders
					.Where(O => O.Finally && O.CreatedDate.Month == DateTime.Now.Month)
					.SumAsync(O => O.Sum);

				return TotalSaleToday;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return 0;
				#endregion
			}
		}

		public async Task<int> GetTotalOrdersTodayAsync()
		{
			try
			{
				int TotalOrdersToday = await Context.Orders
					.Where(O => O.Finally && O.CreatedDate.Day == DateTime.Now.Day)
					.CountAsync();

				return TotalOrdersToday;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return 0;
				#endregion
			}
		}
	}
}
