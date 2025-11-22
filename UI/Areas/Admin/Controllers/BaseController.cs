using Microsoft.AspNetCore.Mvc;
using CoreLayer.Utilities.Security;
using Newtonsoft.Json;

namespace UI.Areas.Admin.Controllers
{
	[Area("Admin")]
	[PermissionChecker(DataLayer.Entities.Users.Permission.Administrator)]
	public class BaseController : Controller
	{
		#region (Sweet Alert)
		#region (Success)
		protected void SuccessAlert()
		{
			var Model = JsonConvert.SerializeObject(CoreLayer.Utilities.JsonAlertType.Success());

			HttpContext.Response.Cookies.Append("SystemAlert", Model);
		}
		protected void SuccessAlert(string Message)
		{
			var Model = JsonConvert.SerializeObject(CoreLayer.Utilities.JsonAlertType.Success(Message));

			HttpContext.Response.Cookies.Append("SystemAlert", Model);
		}
		#endregion

		#region (Info)
		protected void InfoAlert()
		{
			var Model = JsonConvert.SerializeObject(CoreLayer.Utilities.JsonAlertType.Info());

			HttpContext.Response.Cookies.Append("SystemAlert", Model);
		}
		protected void InfoAlert(string Message)
		{
			var Model = JsonConvert.SerializeObject(CoreLayer.Utilities.JsonAlertType.Info(Message));

			HttpContext.Response.Cookies.Append("SystemAlert", Model);
		}
		#endregion

		#region (Error)
		protected void ErrorAlert()
		{
			var Model = JsonConvert.SerializeObject(CoreLayer.Utilities.JsonAlertType.Error());

			HttpContext.Response.Cookies.Append("SystemAlert", Model);
		}
		protected void ErrorAlert(string Message)
		{
			var Model = JsonConvert.SerializeObject(CoreLayer.Utilities.JsonAlertType.Error(Message));

			HttpContext.Response.Cookies.Append("SystemAlert", Model);
		}
		#endregion
		#endregion
	}
}
