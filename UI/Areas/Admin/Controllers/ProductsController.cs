using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace UI.Areas.Admin.Controllers
{
	public class ProductsController : BaseController
	{
		#region (Dependency Injection)
		private readonly CoreLayer.Services.Product.IProductService IProductService;
		private readonly CoreLayer.Services.Category.ICategoryService ICategoryService;
		public ProductsController(CoreLayer.Services.Product.IProductService IProductService, CoreLayer.Services.Category.ICategoryService ICategoryService)
		{
			this.IProductService = IProductService;
			this.ICategoryService = ICategoryService;
		}
		#endregion

		#region (Product)
		#region (Index)
		#region (Get)
		[HttpGet("Admin/Products")]
		public IActionResult Index(CoreLayer.ViewModels.Filter.ProductFilterViewModel ProductFilterViewModel)
		{
			List<DataLayer.Entities.Categories.Category> Categories = ICategoryService.GetCategoriesSync();

			ViewBag.Categories = Categories;

			if (Categories == null)
			{
				ViewBag.Categories = new List<DataLayer.Entities.Categories.Category>();
			}

			return View(IProductService.GetProductsByFilter(ProductFilterViewModel));
		}
		#endregion
		#endregion

		#region (Add)
		#region (Get)
		[HttpGet("Admin/Products/Add")]
		public IActionResult AddProduct()
		{
			List<DataLayer.Entities.Categories.Category> Categories = ICategoryService.GetCategoriesSync();

			ViewBag.Categories = Categories;

			if (Categories == null)
			{
				ViewBag.Categories = new List<DataLayer.Entities.Categories.Category>();
			}

			return View();
		}
		#endregion

		#region (Post)
		[HttpPost("Admin/Products/Add")]
		public async Task<IActionResult> AddProduct(CoreLayer.ViewModels.Product.AddProductViewModel AddProductViewModel)
		{
			if (!ModelState.IsValid)
			{
				#region (Client Side Error)
				return View(AddProductViewModel);
				#endregion
			}

			CoreLayer.ViewModels.Product.AddProductResult Result = await IProductService.AddProductAsync(AddProductViewModel);

			switch (Result)
			{
				#region (Add Product Result)
				case CoreLayer.ViewModels.Product.AddProductResult.SlugExist:
					ErrorAlert("اسلاگ تکراری است!");
					break;
				case CoreLayer.ViewModels.Product.AddProductResult.CodeExist:
					ErrorAlert("کد محصول تکراری است!");
					break;
				case CoreLayer.ViewModels.Product.AddProductResult.Error:
					ErrorAlert("ثبت محصول با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Product.AddProductResult.Success:
					SuccessAlert("ثبت محصول با موفقیت انجام شد.");

					return RedirectToAction("Index");
					#endregion
			}

			List<DataLayer.Entities.Categories.Category> Categories = ICategoryService.GetCategoriesSync();

			ViewBag.Categories = Categories;

			if (Categories == null)
			{
				ViewBag.Categories = new List<DataLayer.Entities.Categories.Category>();
			}

			return View(AddProductViewModel);
		}
		#endregion
		#endregion

		#region (Edit)
		#region (Get)
		[HttpGet("Admin/Products/Edit/{Id}")]
		public IActionResult EditProduct(int Id)
		{
			DataLayer.Entities.Product.Product Product = IProductService.GetProductByIdSync(Id);

			if (Product == null)
			{
				#region (Product Not Found)
				return NotFound();
				#endregion
			}

			CoreLayer.ViewModels.Product.EditProductViewModel EditProductViewModel = CoreLayer.Mappers.Products.ProductMapper.ProductsMapToEditProductViewModel(Product);

			return View(EditProductViewModel);
		}
		#endregion

		#region (Post)
		[HttpPost("Admin/Products/Edit/{Id}")]
		public async Task<IActionResult> EditProduct(CoreLayer.ViewModels.Product.EditProductViewModel EditProductViewModel)
		{
			if (!ModelState.IsValid)
			{
				#region (Client Side Error)
				return View(EditProductViewModel);
				#endregion
			}

			CoreLayer.ViewModels.Product.EditProductResult Result = await IProductService.EditProductAsync(EditProductViewModel);

			switch (Result)
			{
				#region (Edit Product Result)
				case CoreLayer.ViewModels.Product.EditProductResult.SlugExist:
					ErrorAlert("اسلاگ تکراری است!");
					break;
				case CoreLayer.ViewModels.Product.EditProductResult.CodeExist:
					ErrorAlert("کد محصول تکراری است!");
					break;
				case CoreLayer.ViewModels.Product.EditProductResult.Error:
					ErrorAlert("ثبت محصول با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Product.EditProductResult.Success:
					SuccessAlert("ویرایش محصول با موفقیت انجام شد.");

					return RedirectToAction("Index");
					#endregion
			}

			return View(EditProductViewModel);
		}
		#endregion
		#endregion

		#region (Remove)
		#region (Post)
		[HttpPost("Admin/Products/Remove/{Id}")]
		public async Task<IActionResult> RemoveProduct(int Id)
		{
			CoreLayer.ViewModels.Product.RemoveProductResult Result = await IProductService.RemoveProductAsync(Id);

			switch (Result)
			{
				#region (Remove Result)
				case CoreLayer.ViewModels.Product.RemoveProductResult.ProductNotFound:
					ErrorAlert("محصولی یافت نشد!");
					break;
				case CoreLayer.ViewModels.Product.RemoveProductResult.CanNotRemove:
					ErrorAlert("امکان حذف محصول وجود ندارد!");
					break;
				case CoreLayer.ViewModels.Product.RemoveProductResult.Error:
					ErrorAlert("حذف محصول با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Product.RemoveProductResult.Success:
					SuccessAlert("حذف محصول با موفقیت انجام شد.");

					return RedirectToAction("DetailProduct", new { Id });
					#endregion
			}

			return RedirectToAction("Index");
		}
		#endregion
		#endregion

		#region (Delete)
		#region (Post)
		[HttpPost("Admin/Products/Delete/{Id}")]
		public async Task<IActionResult> DeleteProduct(int Id)
		{
			CoreLayer.ViewModels.Product.DeleteProductResult Result = await IProductService.DeleteProductAsync(Id);

			switch (Result)
			{
				#region (Delete Result)
				case CoreLayer.ViewModels.Product.DeleteProductResult.ProductNotFound:
					ErrorAlert("محصولی یافت نشد!");
					break;
				case CoreLayer.ViewModels.Product.DeleteProductResult.CanNotRemove:
					ErrorAlert("امکان حذف محصول وجود ندارد!");
					break;
				case CoreLayer.ViewModels.Product.DeleteProductResult.Error:
					ErrorAlert("حذف محصول با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Product.DeleteProductResult.Success:
					SuccessAlert("حذف محصول با موفقیت انجام شد.");

					return RedirectToAction("Index");
					#endregion
			}

			return RedirectToAction("Index");
		}
		#endregion
		#endregion

		#region (Restore)
		#region (Post)
		[HttpPost("Admin/Products/Restore/{Id}")]
		public async Task<IActionResult> RestoreProduct(int Id)
		{
			CoreLayer.ViewModels.Product.RestoreProductResult Result = await IProductService.RestoreProductAsync(Id);

			switch (Result)
			{
				#region (Restore Result)
				case CoreLayer.ViewModels.Product.RestoreProductResult.ProductNotFound:
					ErrorAlert("محصولی یافت نشد!");
					break;
				case CoreLayer.ViewModels.Product.RestoreProductResult.Error:
					ErrorAlert("بازیابی محصول با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Product.RestoreProductResult.SubCategoryRemoved:
					ErrorAlert("امکان حذف محصول وجود ندارد!");
					break;
				case CoreLayer.ViewModels.Product.RestoreProductResult.Success:
					SuccessAlert("بازیابی محصول با موفقیت انجام شد.");

					return RedirectToAction("DetailProduct", new { Id });
					#endregion
			}

			return RedirectToAction("Index");
		}
		#endregion
		#endregion

		#region (Detail)
		#region (Get)
		[HttpGet("Admin/Products/Detail/{Id}")]
		public async Task<IActionResult> DetailProduct(int Id)
		{
			DataLayer.Entities.Product.Product Product = await IProductService.GetProductDetailAsync(Id);

			if (Product == null)
			{
				return NotFound();
			}

			return View(Product);
		}
		#endregion
		#endregion
		#endregion

		#region (Product Sub)
		#region (Index)
		#region (Get)
		[HttpGet("Admin/ProductSubs/{ProductId}")]
		public async Task<IActionResult> IndexProductSubs(int ProductId)
		{
			List<DataLayer.Entities.Product.ProductSub> ProductSubs = await IProductService.GetProductsSubAsync(ProductId);

			ViewBag.ProductId = ProductId;

			return View(ProductSubs);
		}
		#endregion
		#endregion

		#region (Add)
		#region (Get)
		[HttpGet("Admin/ProductSubs/Add/{ProductId}")]
		public IActionResult AddProductSubs(int ProductId)
		{
			ViewBag.ProductId = ProductId;

			return View();
		}
		#endregion

		#region (Post)
		[HttpPost("Admin/ProductSubs/Add/{ProductId}")]
		public async Task<IActionResult> AddProductSubs(CoreLayer.ViewModels.Product.ProductSub.AddProductSubViewModel AddProductSubViewModel)
		{
			ViewBag.ProductId = AddProductSubViewModel.ProductId;

			if (!ModelState.IsValid)
			{
				#region (Client Side Error)
				return View(AddProductSubViewModel);
				#endregion
			}

			CoreLayer.ViewModels.Product.ProductSub.AddProductSubResult Result = await IProductService.AddProductSubAsync(AddProductSubViewModel);

			switch (Result)
			{
				#region (Add ProductSub Result)
				case CoreLayer.ViewModels.Product.ProductSub.AddProductSubResult.Error:
					ErrorAlert("ثبت محصول با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Product.ProductSub.AddProductSubResult.Success:
					SuccessAlert("ثبت محصول با موفقیت انجام شد.");
					break;
					#endregion
			}

			return RedirectToAction("IndexProductSubs", new { AddProductSubViewModel.ProductId });
		}
		#endregion
		#endregion

		#region (Edit)
		#region (Get)
		[HttpGet("Admin/ProductSubs/Edit/{Id}")]
		public IActionResult EditProductSubs(int Id)
		{
			DataLayer.Entities.Product.ProductSub ProductSub = IProductService.GetProductSubByIdSync(Id);

			if (ProductSub == null)
			{
				return NotFound();
			}

			CoreLayer.ViewModels.Product.ProductSub.EditProductSubViewModel EditProductSubViewModel = CoreLayer.Mappers.Products.ProductMapper.ProductSubMapToEditProductSubViewModel(ProductSub);

			return View(EditProductSubViewModel);
		}
		#endregion

		#region (Post)
		[HttpPost("Admin/ProductSubs/Edit/{Id}")]
		public async Task<IActionResult> EditProductSubs(CoreLayer.ViewModels.Product.ProductSub.EditProductSubViewModel EditProductSubViewModel)
		{
			if (!ModelState.IsValid)
			{
				#region (Client Side Error)
				return View(EditProductSubViewModel);
				#endregion
			}

			CoreLayer.ViewModels.Product.ProductSub.EditProductSubResult Result = await IProductService.EditProductSubAsync(EditProductSubViewModel);

			switch (Result)
			{
				#region (Edit Product Sub Result)
				case CoreLayer.ViewModels.Product.ProductSub.EditProductSubResult.Success:
					SuccessAlert("ویرایش محصول با موفقیت انجام شد.");
					break;
				case CoreLayer.ViewModels.Product.ProductSub.EditProductSubResult.Error:
					ErrorAlert("ویرایش محصول با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Product.ProductSub.EditProductSubResult.ProductSubNotExist:
					ErrorAlert("محصولی یافت نشد!");
					break;
					#endregion
			}

			return RedirectToAction("IndexProductSubs", new { EditProductSubViewModel.ProductId });
		}
		#endregion
		#endregion

		#region (Remove)
		#region (Post)
		[HttpPost("Admin/ProductSubs/Remove/{Id}")]
		public async Task<IActionResult> RemoveProductSubs(int Id)
		{
			CoreLayer.ViewModels.Product.ProductSub.RemoveProductSubResult Result = await IProductService.RemoveProductSubAsync(Id);

			switch (Result)
			{
				#region (Remove Result)
				case CoreLayer.ViewModels.Product.ProductSub.RemoveProductSubResult.ProductSubNotExist:
					ErrorAlert("محصولی یافت نشد!");
					break;
				case CoreLayer.ViewModels.Product.ProductSub.RemoveProductSubResult.Error:
					ErrorAlert("حذف محصول با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Product.ProductSub.RemoveProductSubResult.Success:
					SuccessAlert("حذف محصول با موفقیت انجام شد.");

					return RedirectToAction("DetailProductSub", new { Id });
					#endregion
			}

			return RedirectToAction("IndexProductSubs");
		}
		#endregion
		#endregion

		#region (Delete)
		#region (Post)
		[HttpPost("Admin/ProductSubs/Delete/{Id}")]
		public async Task<IActionResult> DeleteProductSubs(int Id)
		{
			CoreLayer.ViewModels.Product.ProductSub.DeleteProductSubResult Result = await IProductService.DeleteProductSubAsync(Id);

			switch (Result)
			{
				#region (Remove Result)
				case CoreLayer.ViewModels.Product.ProductSub.DeleteProductSubResult.ProductSubNotExist:
					ErrorAlert("محصولی یافت نشد!");
					break;
				case CoreLayer.ViewModels.Product.ProductSub.DeleteProductSubResult.Error:
					ErrorAlert("حذف محصول با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Product.ProductSub.DeleteProductSubResult.Success:
					SuccessAlert("حذف محصول با موفقیت انجام شد.");
					break;
					#endregion
			}

			return RedirectToAction("IndexProductSubs");
		}
		#endregion
		#endregion

		#region (Restore)
		#region (Post)
		[HttpPost("Admin/ProductSubs/Restore/{Id}")]
		public async Task<IActionResult> RestoreProductSubs(int Id)
		{
			CoreLayer.ViewModels.Product.ProductSub.RestoreProductSubResult Result = await IProductService.RestoreProductSubAsync(Id);

			switch (Result)
			{
				#region (Restore Result)
				case CoreLayer.ViewModels.Product.ProductSub.RestoreProductSubResult.ProductRemoved:
					ErrorAlert("امکان بازیابی محصول وجود ندارد!");
					break;
				case CoreLayer.ViewModels.Product.ProductSub.RestoreProductSubResult.ProductSubNotExist:
					ErrorAlert("محصولی یافت نشد!");
					break;
				case CoreLayer.ViewModels.Product.ProductSub.RestoreProductSubResult.Error:
					ErrorAlert("بازیابی محصول با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Product.ProductSub.RestoreProductSubResult.Success:
					SuccessAlert("بازیابی محصول با موفقیت انجام شد.");

					return RedirectToAction("DetailProductSub", new { Id });
					#endregion
			}

			return RedirectToAction("IndexProductSubs");
		}
		#endregion
		#endregion

		#region (Detail)
		#region (Get)
		[HttpGet("Admin/ProductSubs/Detail/{Id}")]
		public async Task<IActionResult> DetailProductSub(int Id)
		{
			DataLayer.Entities.Product.ProductSub ProductSub = await IProductService.GetProductSubDetailAsync(Id);

			if (ProductSub == null)
			{
				return NotFound();
			}

			return View(ProductSub);
		}
		#endregion
		#endregion
		#endregion

		#region (Image Gallery)
		#region (Index)
		#region (Get)
		[HttpGet("Admin/Products/ImageGalleries/{ProductId}")]
		public IActionResult IndexImageGalleries(int ProductId)
		{
			List<DataLayer.Entities.Product.ImageGallery> ImageGalleries = IProductService.GetImageGalleriesSync(ProductId);

			ViewBag.ProductId = ProductId;

			return View(ImageGalleries);
		}
		#endregion
		#endregion

		#region (Add)
		#region (Get)
		[HttpGet("Admin/Products/ImageGalleries/Add/{ProductId}")]
		public IActionResult AddImageGalleries(int ProductId)
		{
			ViewBag.ProductId = ProductId;

			return View();
		}
		#endregion

		#region (Post)
		[HttpPost("Admin/Products/ImageGalleries/Add/{ProductId}")]
		public async Task<IActionResult> AddImageGalleries(CoreLayer.ViewModels.Product.AddProductImageGalleryViewModel AddProductImageGalleryViewModels, int ProductId)
		{
			CoreLayer.ViewModels.Product.AddProductImageGalleryResult Result = await IProductService.AddProductImagesAsync(AddProductImageGalleryViewModels);

			switch (Result)
			{
				case CoreLayer.ViewModels.Product.AddProductImageGalleryResult.Success:
					SuccessAlert("ثبت تصویر با موفقیت انجام شد.");
					break;
				case CoreLayer.ViewModels.Product.AddProductImageGalleryResult.Error:
					ErrorAlert("ثبت تصویر با خطا مواجه شد!");
					break;
			}

			return RedirectToAction("IndexImageGalleries", new { ProductId });
		}
		#endregion
		#endregion

		#region (Delete)
		#region (Get)
		[HttpGet("Admin/Products/ImageGalleries/Delete/{Id}")]
		public IActionResult DeleteImageGalleries(int Id)
		{
			ViewBag.Id = Id;

			DataLayer.Entities.Product.ImageGallery ImageGallery = IProductService.GetImageSync(Id);

			return View(ImageGallery);
		}
		#endregion

		#region (Post)
		[HttpPost("Admin/Products/ImageGalleries/Delete/{Id}")]
		public async Task<IActionResult> DeleteImageGalleries(DataLayer.Entities.Product.ImageGallery ImageGalley)
		{
			CoreLayer.ViewModels.Product.DeleteProductImageGalleryResult Result = await IProductService.DeleteProductImagesAsync(ImageGalley.Id);

			switch (Result)
			{
				case CoreLayer.ViewModels.Product.DeleteProductImageGalleryResult.Success:
					SuccessAlert("حذف تصویر با موفقیت انجام شد.");
					break;
				case CoreLayer.ViewModels.Product.DeleteProductImageGalleryResult.Error:
					ErrorAlert("حذف تصویر با خطا مواجه شد!");
					break;
			}

			return RedirectToAction("IndexImageGalleries", new { ImageGalley.ProductId });
		}
		#endregion
		#endregion
		#endregion
	}
}
