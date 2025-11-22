using DataLayer.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataLayer.Entities.Users
{
	[Table("UserDiscounts", Schema = "Users")]
	public class UserDiscount : Entity
	{
		#region (Relation)
		public int UserId { get; set; }

		[ForeignKey("UserId")]
		public User User { get; set; }

		public int DiscountId { get; set; }

		[ForeignKey("DiscountId")]
		public Discount Discount { get; set; }
		#endregion
	}
}
