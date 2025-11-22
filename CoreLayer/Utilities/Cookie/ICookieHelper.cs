namespace CoreLayer.Utilities.Cookie
{
	public interface ICookieHelper
	{
		DataLayer.Entities.Orders.Order? GetBasket();
		void DeleteBasket();

		ViewModels.Orders.OrderDetails.AddItemToBasketResult AddItemToBasket(ViewModels.Product.OrderDetails.ProductInfoViewModel ProductInfoViewModel);
		ViewModels.Orders.IncreaseItemResult IncreaseItem(int OrderId, int OrderDetailId);
		ViewModels.Orders.DecreaseItemResult DecreaseItem(int OrderId, int OrderDetailId);
		int GenerateId();
		void SetCookie(DataLayer.Entities.Orders.Order Order);
		void UpdateOrder(DataLayer.Entities.Orders.Order Order);
		int GetOrderSumForShow();

	}
}
