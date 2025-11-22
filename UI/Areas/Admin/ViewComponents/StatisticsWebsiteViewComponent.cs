using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace UI.Areas.Admin.ViewComponents
{
	public class StatisticsWebsiteViewComponent : ViewComponent
	{
		#region (Dependency Injection)
		private readonly CoreLayer.Services.Admin.IAdminService IAdminService;
		public StatisticsWebsiteViewComponent(CoreLayer.Services.Admin.IAdminService IAdminService)
		{
			this.IAdminService = IAdminService;
		}
		#endregion

		#region (Invoke)
		public async Task<IViewComponentResult> InvokeAsync()
		{
			CoreLayer.ViewModels.Admin.StatisticsViewModel StatisticsViewModel = await IAdminService.GetStatisticsWebsiteAsync();

			return View("StatisticsWebsite", StatisticsViewModel);
		}
		#endregion
	}
}
