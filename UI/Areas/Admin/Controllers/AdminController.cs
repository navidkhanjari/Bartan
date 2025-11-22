using Microsoft.AspNetCore.Mvc;

namespace UI.Areas.Admin.Controllers
{
	public class AdminController : BaseController
	{
		#region (Index)
		#region (Get)
		[HttpGet("Admin")]
		[HttpGet("Admin/Index")]
		public IActionResult Index()
		{
			return View();
		}
		#endregion
		#endregion
	}
}
