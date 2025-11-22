using CoreLayer.Services.Product;
using Microsoft.AspNetCore.Mvc;

namespace UI.ViewComponents
{
	public class SliderProductsViewComponent : ViewComponent
    {
        #region (Dependency Injection)
        private readonly IProductService _productService;

        public SliderProductsViewComponent(IProductService productService)
        {
            _productService = productService;
        }
        #endregion

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var model = await _productService.GetRandomProductsForShowAsync(12);

            return View("SliderProducts", model);
        }
    }
}
