using DataLayer.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataLayer.Entities.Banners
{
    [Table("Banners", Schema = "Banners")]
	public class Banner : Entity
	{
		#region (Fields)
		public string ImageName { get; set; }
		public string ImageAlt { get; set; }
		public bool Active { get; set; }
		public string Text { get; set; }
		public Position Position { get; set; }
		public string Link { get; set; }
		#endregion
	}
	public enum Position
	{
		Top,
		Bottom
	}
}
