namespace CoreLayer.ViewModels.Product
{
	public class MostVisitedProductsForShow
	{
		#region (Fields)
		public int Id { get; set; }
		public string ImageName { get; set; }
		public string ImageName2 { get; set; }
        public string Code { get; set; }
		public string Title { get; set; }
		public string Slug { get; set; }
		public int Price { get; set; }
		public int OffPrice { get; set; }
		public bool SpecialSell { get; set; }
		public bool Off { get; set; }
		public int SellCount { get; set; }
		public int Visit { get; set; }
		public bool New { get; set; }
		#endregion
	}
}
