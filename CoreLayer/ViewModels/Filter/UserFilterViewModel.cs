using System;

namespace CoreLayer.ViewModels.Filter
{
	public class UserFilterViewModel : Paging.Paging<DataLayer.Entities.Users.User>
	{
		#region (Fields)
		public string Name { get; set; }
		public string Family { get; set; }
		public string UserName { get; set; }
		public string Email { get; set; }
		public string Mobile { get; set; }
		public bool? Active { get; set; }
		public DataLayer.Entities.Users.UserType? Type { get; set; }
		public DateTime? RegisterDateFrom { get; set; }
		public DateTime? RegisterDateTo { get; set; }
		public bool FindAll { get; set; }
		#endregion
	}
}
