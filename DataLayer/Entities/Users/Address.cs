using DataLayer.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataLayer.Entities.Users
{
	[Table("Addresses", Schema = "Users")]
	public class Address : Entity
	{
		#region (Fields)
		[Required]
		[MaxLength(50)]
		public string Shire { get; set; }

		[Required]
		[MaxLength(50)]
		public string City { get; set; }

		[Required]
		[MaxLength(300)]
		public string Detail { get; set; }
		[Required]
		[MaxLength(11)]
		public string Mobile { get; set; }

		public string PostalCode { get; set; }

		public bool Active { get; set; }
		#endregion

		#region (Relation)
		public int UserId { get; set; }

		[ForeignKey("UserId")]
		public User User { get; set; }
		#endregion
	}
}
