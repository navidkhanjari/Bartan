using Microsoft.AspNetCore.Mvc;

namespace UI.ViewComponents
{
    public class TopNavViewComponent : ViewComponent
    {
        public TopNavViewComponent()
        {
            
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View("TopNav");
        }
    }

    public class ContactUsFormViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View("ContactUsForm"); 
        }
    }
}
