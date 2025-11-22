using CoreLayer.Mappers.Products;
using CoreLayer.Services.Product;
using CoreLayer.ViewModels.Product;
using DataLayer.Entities.Product;
using Microsoft.AspNetCore.Mvc;

namespace UI.Controllers
{
    public class ProductController : BaseController
    {
        #region (Dependency Injection)
        private readonly IProductService _productService;
        public ProductController(IProductService ProductService)
        {
            this._productService = ProductService;
        }
        #endregion

        /// <summary>
        /// Product Single
        /// </summary>
        /// <returns>a view of an product</returns>
        [HttpGet("product/{slug}")]
        public async Task<IActionResult> SingleProduct(string slug)
        {
            if (slug == null)
            {
                return NotFound();
            }

            Product product = await _productService.GetProductDetailForShowAsync(slug);

            if (product == null)
            {
                return NotFound();
            }

            _productService.UpdateProductVisit(product.Id);

            DetailProductForShow detailProductForShow =
                ProductMapper.ProductMapToDetailProductForShow(product);

            return View(detailProductForShow);
        }
    }
}
