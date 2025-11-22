using System.Threading.Tasks;

namespace CoreLayer.Services.Admin
{
	public interface IAdminService
	{
		Task<ViewModels.Admin.StatisticsViewModel> GetStatisticsWebsiteAsync();
		Task<int> GetTotalSaleTodayAsync();
		Task<int> GetTotalSaleInTheMonthAsync();
		Task<int> GetTotalOrdersTodayAsync();
	}
}
