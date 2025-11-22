using Microsoft.AspNetCore.Mvc;

namespace UI.ViewComponents
{
    public class FooterViewComponent : ViewComponent
    {
        #region (Dependency Injection)
        public FooterViewComponent()
        {
        }
        #endregion

        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View("Footer");
        }
    }
}
