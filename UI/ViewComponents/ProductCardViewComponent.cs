using DataLayer.Entities.Product;
using Microsoft.AspNetCore.Mvc;

namespace UI.ViewComponents
{
    public class ProductCardViewComponent : ViewComponent
    {
        public ProductCardViewComponent()
        {
        }

        public IViewComponentResult Invoke(Product item)
        {
            return View("ProductCard", item);
        }
    }

}
