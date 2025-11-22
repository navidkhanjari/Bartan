namespace CoreLayer.ViewModels.Filter
{
	public class DiscountFilterViewModel : Paging.Paging<DataLayer.Entities.Users.Discount>
	{
		#region (Fields)
		public string Code { get; set; }
		public bool FindAll { get; set; }
		#endregion
	}
}
