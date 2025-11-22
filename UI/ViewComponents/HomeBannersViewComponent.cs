using CoreLayer.Services.Banner;
using CoreLayer.Services.Product;
using Microsoft.AspNetCore.Mvc;

namespace UI.ViewComponents
{
    public class HomeBannersViewComponent : ViewComponent
    {
        #region (Dependency Injection)
        private readonly IBannerService _bannerService;

        public HomeBannersViewComponent(IBannerService bannerService)
        {
            _bannerService = bannerService;
        }
        #endregion

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var model = await _bannerService.GetBannersForShowAsync(DataLayer.Entities.Banners.Position.Bottom,2);

            return View("HomeBanners", model);
        }
    }
}
