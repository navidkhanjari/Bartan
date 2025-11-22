using DataLayer.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataLayer.Entities.Sliders
{
	[Table("Sliders", Schema = "Sliders")]
	public class Slider : Entity
	{
		#region (Fields)
		public string ImageName { get; set; }
		public bool Active { get; set; }
		public string? Text { get; set; }
		public string? SubTitle { get; set; }
        public string? ImageAlt { get; set; }
		public string? Link { get; set; }
		public Type Type { get; set; }
		#endregion
	}
	public enum Type
	{
		Main,
		Middle
	}
}
