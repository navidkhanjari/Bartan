using CoreLayer.Software;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CoreLayer.Services.Permission
{
	public class PermissionService : IPermissionService
	{
		#region (Dependency Injection)
		private readonly DataLayer.Context.ApplicationContext Context;
		public PermissionService(DataLayer.Context.ApplicationContext Context)
		{
			this.Context = Context;
		}
		#endregion

		#region (Get Permision)
		public async Task<DataLayer.Entities.Users.User> GetPermissionsAsync(string UserName)
		{
			try
			{
				DataLayer.Entities.Users.User User = await Context.Users.Include(U => U.UserPermissions).Where(U => U.UserName == UserName).SingleOrDefaultAsync();

				return User;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}
		#endregion

		#region (Find Permision)
		public async Task<bool> FindPermission(string UserName, DataLayer.Entities.Users.Permission Permission)
		{
			DataLayer.Entities.Users.User User = await GetPermissionsAsync(UserName);

			List<DataLayer.Entities.Users.Permission> UserPermissions = User.UserPermissions.Select(UP => UP.Permission).ToList();

			if (User.Type == DataLayer.Entities.Users.UserType.Admin)
			{
				return true;
			}

			return UserPermissions.IndexOf(Permission) != -1;
		}
		#endregion
	}
}
