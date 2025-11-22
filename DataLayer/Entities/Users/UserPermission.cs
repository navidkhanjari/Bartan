using DataLayer.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataLayer.Entities.Users
{
	[Table("UserPermissions", Schema = "Users")]
	public class UserPermission : Entity
	{
		#region (Fields)
		[Required]
		public Permission Permission { get; set; }
		#endregion

		#region (Relation)
		public int UserId { get; set; }

		[ForeignKey("UserId")]
		public User User { get; set; }
		#endregion
	}
}
