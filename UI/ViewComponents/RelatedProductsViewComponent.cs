using CoreLayer.Services.Product;
using Microsoft.AspNetCore.Mvc;

namespace UI.ViewComponents
{
    public class RelatedProductsViewComponent : ViewComponent
    {
        #region (Dependency Injection)
        private readonly IProductService _productService;

        public RelatedProductsViewComponent(IProductService productService)
        {
            _productService = productService;
        }
        #endregion

        public async Task<IViewComponentResult> InvokeAsync(int productId, int subCategoryId)
        {
            var model = await _productService.GetRelatedProductsForShowAsync(productId, subCategoryId, 8);

            return View("RelatedProducts", model);
        }
    }

}
