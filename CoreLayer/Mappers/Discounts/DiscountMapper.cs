namespace CoreLayer.Mappers.Discounts
{
	public class DiscountMapper
	{
		public static ViewModels.Discount.EditDiscountViewModel DiscountMapToEditDiscountViewModel(DataLayer.Entities.Users.Discount Discount)
		{
			return new ViewModels.Discount.EditDiscountViewModel()
			{
				Id = Discount.Id,
				Code = Discount.Code,
				Percent = Discount.Percent,
				UsableCount = Discount.UsableCount,
				StartDate = Discount.StartDate,
				FinishDate = Discount.FinishDate,
				MaximumPrice = Discount.MaximumPrice,
				MinimumPrice = Discount.MinimumPrice
			};
		}
	}
}
