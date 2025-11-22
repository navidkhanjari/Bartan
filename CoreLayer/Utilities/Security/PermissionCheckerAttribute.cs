using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CoreLayer.Utilities.Security
{
	public class PermissionCheckerAttribute : AuthorizeAttribute, IAuthorizationFilter
	{
		#region (Field)
		private DataLayer.Entities.Users.Permission Permission;
		#endregion

		#region (Constructor)
		public PermissionCheckerAttribute(DataLayer.Entities.Users.Permission Permission)
		{
			this.Permission = Permission;
		}
		#endregion

		#region (On Authorization)
		public void OnAuthorization(AuthorizationFilterContext AuthorizationFilterContext)
		{
			var PermissionService = (Services.Permission.IPermissionService)AuthorizationFilterContext.HttpContext.RequestServices.GetService(typeof(Services.Permission.IPermissionService));

			if (AuthorizationFilterContext.HttpContext.User.Identity.IsAuthenticated)
			{
				var UserName = AuthorizationFilterContext.HttpContext.User.Identity.Name;

				if (!PermissionService.FindPermission(UserName, Permission).Result)
				{
					AuthorizationFilterContext.Result = new RedirectResult("/Login");
				}
			}
			else
			{
				AuthorizationFilterContext.Result = new RedirectResult("/Login");
			}
		}
		#endregion
	}
}
