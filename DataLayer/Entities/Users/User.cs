using DataLayer.Entities;
using DataLayer.Entities.Orders;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataLayer.Entities.Users
{
	[Table("Users", Schema = "Users")]
	public class User : Entity
	{
		#region (Fields)
		[Required]
		[MaxLength(50)]
		public string UserName { get; set; }

		[Required]
		[MaxLength(50)]
		public string Password { get; set; }

		[MaxLength(50)]
		public string? Name { get; set; }

		[MaxLength(50)]
		public string? Family { get; set; }

		[MaxLength(100)]
		public string? Email { get; set; }

		[Required]
		[MaxLength(11)]
		public string Mobile { get; set; }

		[Required]
		public UserType Type { get; set; }

		public bool Active { get; set; }

		public DateTime? LastLogin { get; set; }

		public string? SmsCode { get; set; }
		public DateTime? LastSmsCodeTime { get; set; }
		#endregion

		#region(Relation)
		public ICollection<UserPermission> UserPermissions { get; set; }
		public ICollection<Address> Address { get; set; }
		public ICollection<Order> Orders { get; set; }
		public ICollection<UserDiscount> UserDiscounts { get; set; }
		#endregion

		#region(Methods)
		public User()
		{
			UserPermissions = new List<UserPermission>();
			Address = new List<Address>();
			Orders = new List<Order>();
			UserDiscounts = new List<UserDiscount>();

			Active = true;
			CreatedBy = "System";
			CreatedDate = DateTime.Now;
			Type = UserType.Member;
		}
		#endregion
	}
}
