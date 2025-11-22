using System.Threading.Tasks;

namespace CoreLayer.Services.Discount
{
	public interface IDiscountService
	{
		ViewModels.Filter.DiscountFilterViewModel GetDiscountsByFilter(ViewModels.Filter.DiscountFilterViewModel DiscountFilterViewModel);
		Task<DataLayer.Entities.Users.Discount> GetDiscountByIdAsync(int Id);
		DataLayer.Entities.Users.Discount GetDiscountByIdSync(int Id);
		Task<DataLayer.Entities.Users.Discount> GetDiscountByCodeAsync(string Code);

		Task<ViewModels.Discount.AddDiscountResult> AddDiscountAsync(ViewModels.Discount.AddDiscountViewModel AddDiscountViewModel);
		Task<ViewModels.Discount.EditDiscountResult> EditDiscountAsync(ViewModels.Discount.EditDiscountViewModel EditDiscountViewModel);
		Task<ViewModels.Discount.DeleteDiscountResult> DeleteDiscountAsync(int Id);

		Task<ViewModels.Discount.ApplyDiscountCodeResult> ApplyDiscountCodeAsync(ViewModels.Discount.ApplyDiscountCodeViewModel ApplyDiscountCodeViewModel);
	}
}
