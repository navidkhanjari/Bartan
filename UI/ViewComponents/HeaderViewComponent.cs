using Microsoft.AspNetCore.Mvc;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace UI.ViewComponents
{
    public class HeaderViewComponent : ViewComponent
    {
        #region (Dependency Injection)
        public HeaderViewComponent()
        {
        }
        #endregion

        public async Task<IViewComponentResult> InvokeAsync(bool showBreadcrumb, bool showSlider, string pageName)
        {
            ViewData["pageName"] = pageName;
            ViewData["showBreadcrumb"] = showBreadcrumb;
            ViewData["showSlider"] = showSlider;

            return View("Header");
        }
    }
}
