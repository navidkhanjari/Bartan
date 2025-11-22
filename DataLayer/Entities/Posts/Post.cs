using DataLayer.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataLayer.Entities.Posts
{
	[Table("Posts", Schema = "Posts")]
	public class Post : Entity
	{
		#region (Fields)
		[Required]
		[MaxLength(100)]
		public string Title { get; set; }

		[Required]
		public string Slug { get; set; }

		[Required]
		[MaxLength(250)]
		public string ShortDescription { get; set; }

		[Required]
		public string Description { get; set; }

		[Required]
		public string ImageName { get; set; }

		public int Visit { get; set; }

		#region (Seo Data)
		public string MetaTitle { get; set; }
		public string MetaDescription { get; set; }
		public string MetaKeyWords { get; set; }
		#endregion
		#endregion
	}
}
