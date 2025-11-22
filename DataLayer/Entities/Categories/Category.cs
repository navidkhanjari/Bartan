using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataLayer.Entities.Categories
{
	[Table("Categories", Schema = "Categories")]
	public class Category : Entity
	{
        #region (Fields)
        [Required]
        [MaxLength(300)]
        public string ImageName { get; set; }

		[Required]
		[MaxLength(50)]
		public string Name { get; set; }

		[Required]
		[MaxLength(50)]
		public string Slug { get; set; }

		#region (Seo Data)
		public string MetaTitle { get; set; }
		public string MetaDescription { get; set; }
		public string MetaKeyWords { get; set; }
		#endregion
		#endregion

		#region (Relation)
		public ICollection<SubCategory> SubCategories { get; set; }
		#endregion

		#region (Methods)
		public Category()
		{
			SubCategories = new List<SubCategory>();
		}
		#endregion
	}
}
