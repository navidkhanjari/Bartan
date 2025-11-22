namespace CoreLayer.ViewModels.Filter
{
	public class ProductFilterViewModel : Paging.Paging<DataLayer.Entities.Product.Product>
	{
		#region (Fields)
		public string CategoryName { get; set; }
		public int? SubCategoryId { get; set; }
		public string SubCategoryName { get; set; }
		public string Code { get; set; }
		public string Title { get; set; }
		public ProductType ProductType { get; set; }
		public FilterType? FilterType { get; set; }
		public bool FindAll { get; set; }
		#endregion
	}

	public enum FilterType
	{
		MostExpensive,
		MostCheapest,
		MostVisit,
		MostSell,
	}

	public enum ProductType
	{
		All,
		SpecialSell,
		Off
	}
}
