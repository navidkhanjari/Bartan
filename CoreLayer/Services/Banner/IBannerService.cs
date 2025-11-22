using System.Collections.Generic;
using System.Threading.Tasks;

namespace CoreLayer.Services.Banner
{
	public interface IBannerService
	{
		Task<List<DataLayer.Entities.Banners.Banner>> GetBannersAsync();
		Task<DataLayer.Entities.Banners.Banner> GetBannerByIdAsync(int Id);
		DataLayer.Entities.Banners.Banner GetBannerByIdSync(int Id);

		Task<List<DataLayer.Entities.Banners.Banner>> GetBannersForShowAsync(DataLayer.Entities.Banners.Position Position, int Take);

		Task<ViewModels.Banner.AddBannerResult> AddBannerAsync(ViewModels.Banner.AddBannerViewModel AddBannerViewModel);
		Task<ViewModels.Banner.EditBannerResult> EditBannerAsync(ViewModels.Banner.EditBannerViewModel EditBannerViewModel);
		Task<ViewModels.Banner.DeleteBannerResult> DeleteBannerAsync(int Id);
		Task<ViewModels.Banner.ActiveBannerResult> ActiveBannerAsync(int Id);
		Task<ViewModels.Banner.DeactiveBannerResult> DeactiveBannerAsync(int Id);
	}
}
