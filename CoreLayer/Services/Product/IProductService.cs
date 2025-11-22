using CoreLayer.ViewModels.Filter;
using CoreLayer.ViewModels.Product;
using CoreLayer.ViewModels.Product.ProductSub;

namespace CoreLayer.Services.Product
{
	public interface IProductService
	{
		ProductFilterViewModel GetProductsByFilter(ProductFilterViewModel ProductFilterViewModel);
		Task<DataLayer.Entities.Product.Product> GetProductByIdAsync(int Id);
		DataLayer.Entities.Product.Product GetProductByIdSync(int Id);
		Task<DataLayer.Entities.Product.Product> GetProductByCodeAsync(string Code);
		Task<DataLayer.Entities.Product.Product> GetProductBySlugAsync(string Slug);
		Task<DataLayer.Entities.Product.Product> GetProductDetailAsync(int Id);

		Task<List<DataLayer.Entities.Product.Product>> GetMostVisitedProductsForShowAsync(int? Take);
		Task<List<DataLayer.Entities.Product.Product>> GetMostSellingProductsForShowAsync(int? Take);
		Task<List<DataLayer.Entities.Product.Product>> GetRecentProductsForShowAsync(int? Take);
		Task<List<DataLayer.Entities.Product.Product>> GetRelatedProductsForShowAsync(int productId,int subCategoryId, int? Take);
		Task<List<DataLayer.Entities.Product.Product>> GetOffProductsForShowAsync(int? Take);
		Task<List<DataLayer.Entities.Product.Product>> GetRandomProductsForShowAsync(int? Take);

        Task<DataLayer.Entities.Product.Product> GetProductDetailForShowAsync(string Slug);

		string GetImageNameFromGalleries(int ProductId);

		Task<AddProductResult> AddProductAsync(AddProductViewModel AddProductViewModel);
		Task<EditProductResult> EditProductAsync(EditProductViewModel EditProductViewModel);
		Task<RemoveProductResult> RemoveProductAsync(int Id);
		Task<RestoreProductResult> RestoreProductAsync(int Id);
		Task<DeleteProductResult> DeleteProductAsync(int Id);

		Task<List<DataLayer.Entities.Product.ProductSub>> GetProductsSubAsync(int ProductId);
		Task<DataLayer.Entities.Product.ProductSub> GetProductSubByIdAsync(int Id);
		DataLayer.Entities.Product.ProductSub GetProductSubByIdSync(int Id);
		Task<DataLayer.Entities.Product.ProductSub> GetProductSubDetailAsync(int Id);

		Task<AddProductSubResult> AddProductSubAsync(AddProductSubViewModel AddProductSubViewModel);
		Task<EditProductSubResult> EditProductSubAsync(EditProductSubViewModel EditProductSubViewModel);
		Task<RemoveProductSubResult> RemoveProductSubAsync(int Id);
		Task<RestoreProductSubResult> RestoreProductSubAsync(int Id);
		Task<DeleteProductSubResult> DeleteProductSubAsync(int Id);

		List<DataLayer.Entities.Product.ImageGallery> GetImageGalleriesSync(int ProductId);
		DataLayer.Entities.Product.ImageGallery GetImageSync(int Id);
		Task<AddProductImageGalleryResult> AddProductImagesAsync(AddProductImageGalleryViewModel AddProductImageGalleryViewModel);
		Task<DeleteProductImageGalleryResult> DeleteProductImagesAsync(int Id);

		List<string> GetCollorsNameByProductCodeSync(string Code);
		List<string> GetSizesOfProductFromColorSync(string Code, string ColorName);

		void UpdateProductVisit(int Id);
	}
}
