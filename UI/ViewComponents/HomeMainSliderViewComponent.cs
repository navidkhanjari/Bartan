using CoreLayer.Services.Slider;
using Microsoft.AspNetCore.Mvc;

namespace UI.ViewComponents
{
    public class HomeMainSliderViewComponent : ViewComponent
    {
        private readonly ISliderService _sliderService;
        public HomeMainSliderViewComponent(ISliderService sliderService)
        {
            _sliderService = sliderService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var model = await _sliderService.GetSlidersForShowAsync(DataLayer.Entities.Sliders.Type.Main,3);

            return View("HomeMainSlider", model);
        }
    }
}
