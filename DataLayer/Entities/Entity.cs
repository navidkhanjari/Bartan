using System;
using System.ComponentModel.DataAnnotations;

namespace DataLayer.Entities
{
	public class Entity
	{
		[Key]
		public int Id { get; set; }

		[MaxLength(50)]

		public string? CreatedBy { get; set; } = "System";

		public DateTime CreatedDate { get; set; } = DateTime.Now;

					
		public bool Modified { get; set; }

		[MaxLength(50)]
		public string? ModifiedBy { get; set; }


		public bool Removed { get; set; }

		[MaxLength(50)]
		public string? RemovedBy { get; set; }
	}
}
