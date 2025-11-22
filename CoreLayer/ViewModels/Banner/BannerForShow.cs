namespace CoreLayer.ViewModels.Banner
{
	public class BannerForShow
	{
		#region (Fields)
		public string ImageName { get; set; }
		public string ImageAlt { get; set; }
		public bool Active { get; set; }
		public string Text { get; set; }
		public DataLayer.Entities.Banners.Position Position { get; set; }
		public string Link { get; set; }
		#endregion
	}
}
