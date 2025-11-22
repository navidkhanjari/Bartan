using System.Threading.Tasks;

namespace CoreLayer.Services.Permission
{
	public interface IPermissionService
	{
		Task<DataLayer.Entities.Users.User> GetPermissionsAsync(string UserName);
		Task<bool> FindPermission(string UserName, DataLayer.Entities.Users.Permission Permission);
	}
}
