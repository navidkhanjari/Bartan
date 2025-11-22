using DataLayer.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataLayer.Entities.Users
{
	[Table("Discounts", Schema = "Users")]
	public class Discount : Entity
	{
		#region (Fields)
		[Required]
		[MaxLength(50)]
		public string Code { get; set; }

		[Required]
		public int Percent { get; set; }

		public int? UsableCount { get; set; }

		public int? MaximumPrice { get; set; }
		public int? MinimumPrice { get; set; }

		public DateTime? StartDate { get; set; }
		public DateTime? FinishDate { get; set; }
		#endregion

		#region (Relation)
		public ICollection<UserDiscount> UserDiscounts { get; set; }
		#endregion

		#region (Methods)
		public Discount()
		{
			UserDiscounts = new List<UserDiscount>();
		}
		#endregion
	}
}
