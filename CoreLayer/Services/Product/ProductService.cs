using CoreLayer.Software;
using CoreLayer.Utilities;
using CoreLayer.ViewModels.Filter;
using CoreLayer.ViewModels.Product;
using CoreLayer.ViewModels.Product.ProductSub;
using DataLayer.Entities.Product;
using Microsoft.EntityFrameworkCore;

namespace CoreLayer.Services.Product
{
	public class ProductService : IProductService
	{
		#region (Dependency Injection)
		private readonly DataLayer.Context.ApplicationContext Context;
		public ProductService(DataLayer.Context.ApplicationContext Context)
		{
			this.Context = Context;
		}
		#endregion

		#region (Product)
		#region (Get Product)
		#region (By Id)
		#region (Async)
		public async Task<DataLayer.Entities.Product.Product> GetProductByIdAsync(int Id)
		{
			try
			{
				DataLayer.Entities.Product.Product Product = await Context.Products.Where(P => P.Id == Id).SingleOrDefaultAsync();

				return Product;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}
		#endregion

		#region (Sync)
		public DataLayer.Entities.Product.Product GetProductByIdSync(int Id)
		{
			try
			{
				DataLayer.Entities.Product.Product Product = Context.Products.Include(P => P.SubCategory).ThenInclude(P => P.Category).Where(P => P.Id == Id).SingleOrDefault();

				return Product;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}
		#endregion

		#region (Detail)
		public async Task<DataLayer.Entities.Product.Product> GetProductDetailAsync(int Id)
		{
			try
			{
				DataLayer.Entities.Product.Product Product = await Context.Products.Include(P => P.SubCategory).ThenInclude(S => S.Category)
					.Include(P => P.ProductSubs).Include(P => P.OrderDetails).Where(P => P.Id == Id).SingleOrDefaultAsync();

				return Product;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}
		#endregion
		#endregion

		#region (By Code)
		public async Task<DataLayer.Entities.Product.Product> GetProductByCodeAsync(string Code)
		{
			try
			{
				DataLayer.Entities.Product.Product Product = await Context.Products.Where(P => P.Code == Code).SingleOrDefaultAsync();

				return Product;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}
		#endregion

		#region (By Slug)
		public async Task<DataLayer.Entities.Product.Product> GetProductBySlugAsync(string Slug)
		{
			try
			{
				DataLayer.Entities.Product.Product Product = await Context.Products.Where(P => P.Slug == Slug.ToSlug()).SingleOrDefaultAsync();

				return Product;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}

		public async Task<DataLayer.Entities.Product.Product> GetProductDetailForShowAsync(string Slug)
		{
			try
			{
				DataLayer.Entities.Product.Product Product = await Context.Products.Where(P => P.Slug == Slug && P.Available).SingleOrDefaultAsync();

				return Product;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}
		#endregion
		#endregion

		#region (Get Products)
		#region (By Filter)
		#region (Sync)
		public ProductFilterViewModel GetProductsByFilter(ProductFilterViewModel ProductFilterViewModel)
		{
			var Query = Context.Products.OrderByDescending(P => P.CreatedDate).Include(P => P.SubCategory).AsQueryable();

			if (ProductFilterViewModel.FindAll)
			{
				#region (Find All Products)
				ProductFilterViewModel.Build(Query.Count()).SetEntities(Query);

				return ProductFilterViewModel;
				#endregion
			}

			#region (Filter)
			if (ProductFilterViewModel.CategoryName != null)
			{
				Query = Query.Where(P => P.SubCategory.Category.Name == ProductFilterViewModel.CategoryName);
			}

			if (ProductFilterViewModel.SubCategoryId != null)
			{
				Query = Query.Where(P => P.SubCategoryId == ProductFilterViewModel.SubCategoryId);
			}

			if (ProductFilterViewModel.SubCategoryName != null)
			{
				Query = Query.Where(P => P.SubCategory.Name == ProductFilterViewModel.SubCategoryName.SlugToText());
			}

			if (ProductFilterViewModel.Code != null)
			{
				Query = Query.Where(P => P.Code == ProductFilterViewModel.Code);
			}

			if (ProductFilterViewModel.Title != null)
			{
				Query = Query.Where(P => P.Title.Contains(ProductFilterViewModel.Title));
			}

			if (ProductFilterViewModel.ProductType == ProductType.Off)
			{
				Query = Query.Where(P => P.Off == true);

			}
			else if (ProductFilterViewModel.ProductType == ProductType.SpecialSell)
			{
				Query = Query.Where(P => P.SpecialSell == true);
			}

			if (ProductFilterViewModel.FilterType != null)
			{
				switch (ProductFilterViewModel.FilterType)
				{
					case FilterType.MostExpensive:
						Query = Query.OrderByDescending(P => P.Price);
						break;

					case FilterType.MostCheapest:
						Query = Query.OrderBy(P => P.Price);
						break;

					case FilterType.MostVisit:
						Query = Query.OrderByDescending(P => P.Visit);
						break;

					case FilterType.MostSell:
						Query = Query.OrderByDescending(P => P.SellCount);
						break;
				}
			}
			#endregion

			ProductFilterViewModel.Build(Query.Count()).SetEntities(Query);

			return ProductFilterViewModel;
		}
		#endregion
		#endregion

		#region (For Show)
		public async Task<List<DataLayer.Entities.Product.Product>> GetMostVisitedProductsForShowAsync(int? Take)
		{
			try
			{
				List<DataLayer.Entities.Product.Product> Products = await Context.Products
					.Where(P => !P.Removed && P.Available)
					.OrderByDescending(P => P.Visit)
					.ToListAsync();

				if (Take != null)
				{
					return Products.Take((int)Take).ToList();
				}

				return Products;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}

		public async Task<List<DataLayer.Entities.Product.Product>> GetMostSellingProductsForShowAsync(int? Take)
		{
			try
			{
				List<DataLayer.Entities.Product.Product> Products = await Context.Products
					.Where(P => !P.Removed && P.Available)
					.OrderByDescending(P => P.SellCount)
					.ToListAsync();

				if (Take != null)
				{
					return Products.Take((int)Take).ToList();
				}

				return Products;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}

		public async Task<List<DataLayer.Entities.Product.Product>> GetRecentProductsForShowAsync(int? Take)
		{
			try
			{
				List<DataLayer.Entities.Product.Product> Products = await Context.Products
					.Where(P => !P.Removed && P.Available)
					.OrderBy(P => P.CreatedDate)
					.ToListAsync();

				if (Take != null)
				{
					return Products.Take((int)Take).ToList();
				}

				return Products;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}

		public async Task<List<DataLayer.Entities.Product.Product>> GetOffProductsForShowAsync(int? Take)
		{
			try
			{
				int count = Take ?? 8;

				List<DataLayer.Entities.Product.Product> products = await Context.Products
					.Where(p => !p.Removed && p.Available && p.Off)
					.Take(count)
					.ToListAsync();

				return products;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}

		public async Task<List<DataLayer.Entities.Product.Product>> GetRandomProductsForShowAsync(int? Take)
		{
			try
			{
				int count = Take ?? 8;

				List<DataLayer.Entities.Product.Product> products = await Context.Products
					.Where(p => !p.Removed && p.Available)
					.OrderBy(p => Guid.NewGuid().ToString())
					.Take(count)
					.ToListAsync();

				return products;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}

		public async Task<List<DataLayer.Entities.Product.Product>> GetRelatedProductsForShowAsync(int productId, int subCategoryId, int? Take)
		{
			try
			{
				int count = Take ?? 8;

				List<DataLayer.Entities.Product.Product> products = await Context.Products
					.Where(p => !p.Removed && p.Available && p.Id != productId && p.SubCategoryId == subCategoryId)
					.OrderBy(p => Guid.NewGuid().ToString())
					.Take(count)
					.ToListAsync();

				return products;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}
		#endregion
		#endregion

		#region (Get Collers Name)
		public List<string> GetCollorsNameByProductCodeSync(string Code)
		{
			try
			{
				List<string> CollorsName = Context.ProductSubs.Where(P => P.Code == Code).Select(P => P.ColorName).ToList();

				if (CollorsName == null || CollorsName != null & CollorsName.Count < 0)
				{
					return null;
				}

				List<string> Names = new List<string>();

				for (int Index = 0; Index < CollorsName.Count; Index++)
				{
					string ColorName = CollorsName[Index].ToString();

					if (!Names.Any(n => n.Contains(ColorName)))
					{
						Names.Add(ColorName.Trim());
					}
				}

				return Names;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}
		#endregion

		#region (Get Sizes)
		public List<string> GetSizesOfProductFromColorSync(string Code, string ColorName)
		{
			try
			{
				List<string> Sizes = Context.ProductSubs
					.Where(P => P.Code == Code && P.ColorName == ColorName.Trim())
					.Select(P => P.Size.ToString())
					.ToList();

				if (Sizes == null || Sizes != null & Sizes.Count < 0)
				{
					return null;
				}

				return Sizes;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}
		#endregion

		#region (Add)
		public async Task<AddProductResult> AddProductAsync(AddProductViewModel AddProductViewModel)
		{
			try
			{
				DataLayer.Entities.Product.Product ExistSlug = await GetProductBySlugAsync(AddProductViewModel.Slug);

				if (ExistSlug != null)
				{
					#region (Slug Is Exist)
					return AddProductResult.SlugExist;
					#endregion
				}

				DataLayer.Entities.Product.Product ExistCode = await GetProductByCodeAsync(AddProductViewModel.Code);

				if (ExistCode != null)
				{
					#region (Product Code Is Exist)
					return AddProductResult.CodeExist;
					#endregion
				}

				#region (Add Product)
				DataLayer.Entities.Product.Product Product = new DataLayer.Entities.Product.Product();

				Product.SubCategoryId = AddProductViewModel.SubCategoryId;
				Product.Title = AddProductViewModel.Title.Trim();
				Product.Description = AddProductViewModel.Description.Trim();
				Product.ShortDescription = AddProductViewModel.ShortDescription.Trim();
				Product.Code = AddProductViewModel.Code.Trim();
				Product.Price = AddProductViewModel.Price;
				Product.Slug = AddProductViewModel.Slug.ToSlug();
				Product.Off = AddProductViewModel.Off;
				Product.OffPrice = AddProductViewModel.OffPrice;
				Product.SpecialSell = AddProductViewModel.SpecialSell;
				Product.ProductType = AddProductViewModel.ProductType;

				Product.ImageName = Guid.NewGuid().ToString("N") + Path.GetExtension(AddProductViewModel.Image.FileName);
				Product.ImageName2 = Guid.NewGuid().ToString("N") + Path.GetExtension(AddProductViewModel.Image2.FileName);

				Product.Available = true;
				Product.Visit = 0;
				Product.SellCount = 0;

				Product.MetaTitle = AddProductViewModel.MetaTitle.Trim();
				Product.MetaKeyWords = AddProductViewModel.MetaKeyWords.Trim();
				Product.MetaDescription = AddProductViewModel.MetaDescription.Trim();

				#region (Add Image To Server)
				AddProductViewModel.Image.AddImageToServer(Product.ImageName, FilePath.ProductImageUploadPath, 250, 250, FilePath.ProductImageThumbUploadPath);
				AddProductViewModel.Image2.AddImageToServer(Product.ImageName2, FilePath.ProductImageUploadPath, 250, 250, FilePath.ProductImageThumbUploadPath);
				#endregion

				Product.CreatedBy = "ADMIN";
				Product.CreatedDate = DateTime.Now;

				Context.Products.Add(Product);

				await Context.SaveChangesAsync();
				#endregion

				return AddProductResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return AddProductResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Edit)
		public async Task<EditProductResult> EditProductAsync(EditProductViewModel EditProductViewModel)
		{
			try
			{
				DataLayer.Entities.Product.Product ExistSlug = await GetProductBySlugAsync(EditProductViewModel.Slug);

				if (ExistSlug != null && ExistSlug.Id != EditProductViewModel.Id)
				{
					#region (Slug Is Exist)
					return EditProductResult.SlugExist;
					#endregion
				}

				DataLayer.Entities.Product.Product ExistCode = await GetProductByCodeAsync(EditProductViewModel.Code);

				if (ExistCode != null && ExistCode.Id != EditProductViewModel.Id)
				{
					#region (Product Code Is Exist)
					return EditProductResult.CodeExist;
					#endregion
				}

				#region (Edit Product)
				DataLayer.Entities.Product.Product Product = await GetProductByIdAsync(EditProductViewModel.Id);

				Product.Title = EditProductViewModel.Title.Trim();
				Product.Description = EditProductViewModel.Description.Trim();
				Product.Code = EditProductViewModel.Code.Trim();
				Product.Price = EditProductViewModel.Price;
				Product.Slug = EditProductViewModel.Slug.ToSlug();
				Product.Off = EditProductViewModel.Off;
				Product.OffPrice = EditProductViewModel.OffPrice;
				Product.SpecialSell = EditProductViewModel.SpecialSell;
				Product.Available = EditProductViewModel.Available;
				Product.ProductType = EditProductViewModel.ProductType;

				if (EditProductViewModel.NewImage != null)
				{
					#region (Delete Old Image)
					var ImagePath = Path.Combine(Directory.GetCurrentDirectory(), FilePath.ProductImageUploadPath, Product.ImageName);
					var ImageThumbPath = Path.Combine(Directory.GetCurrentDirectory(), FilePath.ProductImageThumbUploadPath, Product.ImageName);

					if (File.Exists(ImagePath) && File.Exists(ImageThumbPath))
					{
						File.Delete(ImageThumbPath);
						File.Delete(ImagePath);
					}
					#endregion

					Product.ImageName = Guid.NewGuid().ToString("N") + Path.GetExtension(EditProductViewModel.NewImage.FileName);

					#region (Add New Image To Server)
					EditProductViewModel.NewImage.AddImageToServer(Product.ImageName, FilePath.ProductImageUploadPath, 250, 250, FilePath.ProductImageThumbUploadPath);
					#endregion
				}

				if (EditProductViewModel.NewImage2 != null)
				{
					#region (Delete Old Image)
					var ImagePath = Path.Combine(Directory.GetCurrentDirectory(), FilePath.ProductImageUploadPath, Product.ImageName2);
					var ImageThumbPath = Path.Combine(Directory.GetCurrentDirectory(), FilePath.ProductImageThumbUploadPath, Product.ImageName2);

					if (File.Exists(ImagePath) && File.Exists(ImageThumbPath))
					{
						File.Delete(ImageThumbPath);
						File.Delete(ImagePath);
					}
					#endregion

					Product.ImageName2 = Guid.NewGuid().ToString("N") + Path.GetExtension(EditProductViewModel.NewImage2.FileName);

					#region (Add New Image To Server)
					EditProductViewModel.NewImage2.AddImageToServer(Product.ImageName2, FilePath.ProductImageUploadPath, 250, 250, FilePath.ProductImageThumbUploadPath);
					#endregion
				}

				Product.MetaTitle = EditProductViewModel.MetaTitle.Trim();
				Product.MetaKeyWords = EditProductViewModel.MetaKeyWords.Trim();
				Product.MetaDescription = EditProductViewModel.MetaDescription.Trim();

				Product.Modified = true;
				Product.ModifiedBy = "ADMIN";

				Context.Products.Update(Product);

				await Context.SaveChangesAsync();
				#endregion

				return EditProductResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return EditProductResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Remove)
		public async Task<RemoveProductResult> RemoveProductAsync(int Id)
		{
			try
			{
				DataLayer.Entities.Product.Product Product = await GetProductByIdAsync(Id);

				if (Product == null)
				{
					return RemoveProductResult.ProductNotFound;
				}

				bool ProductSub = await Context.ProductSubs.AnyAsync(P => P.ProductId == Product.Id && !P.Removed);

				if (ProductSub)
				{
					return RemoveProductResult.CanNotRemove;
				}

				Product.Removed = true;
				Product.RemovedBy = "ADMIN";

				await Context.SaveChangesAsync();

				return RemoveProductResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return RemoveProductResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Restore)
		public async Task<RestoreProductResult> RestoreProductAsync(int Id)
		{
			try
			{
				DataLayer.Entities.Product.Product Product = await GetProductByIdAsync(Id);

				if (Product == null)
				{
					return RestoreProductResult.ProductNotFound;
				}

				bool ProductSubCategory = await Context.SubCategories.AnyAsync(S => S.Id == Product.SubCategoryId && S.Removed);

				if (ProductSubCategory)
				{
					return RestoreProductResult.SubCategoryRemoved;
				}

				Product.Removed = false;
				Product.RemovedBy = "ADMIN";

				await Context.SaveChangesAsync();

				return RestoreProductResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return RestoreProductResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Delete)
		public async Task<DeleteProductResult> DeleteProductAsync(int Id)
		{
			try
			{
				DataLayer.Entities.Product.Product Product = await GetProductByIdAsync(Id);

				if (Product == null)
				{
					return DeleteProductResult.ProductNotFound;
				}

				bool ProductSub = await Context.ProductSubs.AnyAsync(P => P.ProductId == Product.Id);

				if (ProductSub)
				{
					return DeleteProductResult.CanNotRemove;
				}

				Context.Remove(Product);

				await Context.SaveChangesAsync();

				return DeleteProductResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return DeleteProductResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Update Visit)
		public void UpdateProductVisit(int Id)
		{
			try
			{
				DataLayer.Entities.Product.Product Product = GetProductByIdSync(Id);

				if (Product != null)
				{
					Product.Visit++;

					Context.Products.Update(Product);

					Context.SaveChanges();
				}
			}
			catch
			{

			}
		}
		#endregion
		#endregion

		#region (Product Sub)
		#region (Get Product Sub)
		#region (By Id)
		#region (Async)
		public async Task<DataLayer.Entities.Product.ProductSub> GetProductSubByIdAsync(int Id)
		{
			try
			{
				DataLayer.Entities.Product.ProductSub ProductSub = await Context.ProductSubs.Where(P => P.Id == Id).SingleOrDefaultAsync();

				return ProductSub;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}
		#endregion

		#region (Sync)
		public DataLayer.Entities.Product.ProductSub GetProductSubByIdSync(int Id)
		{
			try
			{
				DataLayer.Entities.Product.ProductSub ProductSub = Context.ProductSubs.Where(P => P.Id == Id).SingleOrDefault();

				return ProductSub;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}
		#endregion

		#region (Detail)
		public async Task<DataLayer.Entities.Product.ProductSub> GetProductSubDetailAsync(int Id)
		{
			try
			{
				DataLayer.Entities.Product.ProductSub ProductSub = await Context.ProductSubs.Where(P => P.Id == Id).SingleOrDefaultAsync();

				return ProductSub;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}
		#endregion
		#endregion
		#endregion

		#region (Get Products)
		public async Task<List<DataLayer.Entities.Product.ProductSub>> GetProductsSubAsync(int ProductId)
		{
			try
			{
				List<DataLayer.Entities.Product.ProductSub> ProductSubs = await Context.ProductSubs.Where(P => P.ProductId == ProductId).ToListAsync();

				return ProductSubs;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}
		#endregion

		#region (Add)
		public async Task<AddProductSubResult> AddProductSubAsync(AddProductSubViewModel AddProductSubViewModel)
		{
			try
			{
				DataLayer.Entities.Product.Product Product = await GetProductByIdAsync(AddProductSubViewModel.ProductId);

				DataLayer.Entities.Product.ProductSub ProductSub = new DataLayer.Entities.Product.ProductSub();

				ProductSub.ProductId = AddProductSubViewModel.ProductId;
				ProductSub.Code = Product.Code;
				ProductSub.ColorCode = AddProductSubViewModel.ColorCode.Trim();
				ProductSub.ColorName = AddProductSubViewModel.ColorName.Trim().ToLower();
				ProductSub.Count = AddProductSubViewModel.Count;
				ProductSub.Size = AddProductSubViewModel.Size;
				ProductSub.NumericSize = AddProductSubViewModel.NumericSize;

				ProductSub.CreatedBy = "ADMIN";
				ProductSub.CreatedDate = DateTime.Now;

				Context.ProductSubs.Add(ProductSub);

				await Context.SaveChangesAsync();

				return AddProductSubResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return AddProductSubResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Edit)
		public async Task<EditProductSubResult> EditProductSubAsync(EditProductSubViewModel EditProductSubViewModel)
		{
			try
			{
				DataLayer.Entities.Product.Product Product = await GetProductByIdAsync(EditProductSubViewModel.ProductId);

				DataLayer.Entities.Product.ProductSub ProductSub = await GetProductSubByIdAsync(EditProductSubViewModel.Id);

				if (ProductSub == null)
				{
					return EditProductSubResult.ProductSubNotExist;
				}

				ProductSub.Code = Product.Code;
				ProductSub.ColorCode = EditProductSubViewModel.ColorCode.Trim();
				ProductSub.ColorName = EditProductSubViewModel.ColorName.Trim();
				ProductSub.Count = EditProductSubViewModel.Count;
				ProductSub.Size = EditProductSubViewModel.Size;
				ProductSub.NumericSize = EditProductSubViewModel.NumericSize;

				ProductSub.ModifiedBy = "ADMIN";
				ProductSub.Modified = true;

				await Context.SaveChangesAsync();

				return EditProductSubResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return EditProductSubResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Remove)
		public async Task<RemoveProductSubResult> RemoveProductSubAsync(int Id)
		{
			try
			{
				DataLayer.Entities.Product.ProductSub ProductSub = await GetProductSubByIdAsync(Id);

				if (ProductSub == null)
				{
					return RemoveProductSubResult.ProductSubNotExist;
				}

				ProductSub.Removed = true;
				ProductSub.RemovedBy = "ADMIN";

				await Context.SaveChangesAsync();

				return RemoveProductSubResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return RemoveProductSubResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Restore)
		public async Task<RestoreProductSubResult> RestoreProductSubAsync(int Id)
		{
			try
			{
				DataLayer.Entities.Product.ProductSub ProductSub = await GetProductSubByIdAsync(Id);

				if (ProductSub == null)
				{
					return RestoreProductSubResult.Error;
				}

				bool ProductExist = await Context.Products.AnyAsync(P => P.Id == ProductSub.ProductId && P.Removed);

				if (ProductExist)
				{
					return RestoreProductSubResult.ProductRemoved;
				}

				ProductSub.Removed = false;
				ProductSub.RemovedBy = "";

				await Context.SaveChangesAsync();

				return RestoreProductSubResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return RestoreProductSubResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Delete)
		public async Task<DeleteProductSubResult> DeleteProductSubAsync(int Id)
		{
			try
			{
				DataLayer.Entities.Product.ProductSub ProductSub = await GetProductSubByIdAsync(Id);

				if (ProductSub == null)
				{
					return DeleteProductSubResult.ProductSubNotExist;
				}

				Context.ProductSubs.Remove(ProductSub);

				await Context.SaveChangesAsync();

				return DeleteProductSubResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return DeleteProductSubResult.Error;
				#endregion
			}
		}
		#endregion
		#endregion

		#region (Product Image Gallery)
		#region (Get)
		public List<DataLayer.Entities.Product.ImageGallery> GetImageGalleriesSync(int ProductId)
		{
			try
			{
				List<DataLayer.Entities.Product.ImageGallery> ImageGalleries = Context.ImageGalleries.Where(I => I.ProductId == ProductId).ToList();

				return ImageGalleries;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}

		public DataLayer.Entities.Product.ImageGallery GetImageSync(int Id)
		{
			try
			{
				DataLayer.Entities.Product.ImageGallery ImageGallery = Context.ImageGalleries.Include(I => I.Product).Where(I => I.Id == Id).SingleOrDefault();

				return ImageGallery;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}
		#endregion

		#region (Get Image Name From Galleries)
		public string GetImageNameFromGalleries(int ProductId)
		{
			try
			{
				List<DataLayer.Entities.Product.ImageGallery> ImageGallery = GetImageGalleriesSync(ProductId);

				if (ImageGallery != null)
				{
					return ImageGallery[0].ImageName;
				}

				return null;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}
		#endregion

		#region (Add)
		public async Task<AddProductImageGalleryResult> AddProductImagesAsync(AddProductImageGalleryViewModel AddProductImageGalleryViewModel)
		{
			try
			{
				for (int Index = 0; Index < AddProductImageGalleryViewModel.Image.Count; Index++)
				{
					DataLayer.Entities.Product.ImageGallery ImageGallery = new DataLayer.Entities.Product.ImageGallery();

					ImageGallery.ProductId = AddProductImageGalleryViewModel.ProductId;

					ImageGallery.ImageName = Guid.NewGuid().ToString("N") + Path.GetExtension(AddProductImageGalleryViewModel.Image[Index].FileName);

					#region (Add Image To Server)
					AddProductImageGalleryViewModel.Image[Index].AddImageToServer(ImageGallery.ImageName, FilePath.ProductImageGalleryUploadPath, 250, 250, FilePath.ProductImageGalleryThumbUploadPath);
					#endregion

					ImageGallery.CreatedBy = "ADMIN";
					ImageGallery.CreatedDate = DateTime.Now;

					Context.ImageGalleries.Add(ImageGallery);
				}

				await Context.SaveChangesAsync();

				return AddProductImageGalleryResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return AddProductImageGalleryResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Delete)
		public async Task<DeleteProductImageGalleryResult> DeleteProductImagesAsync(int Id)
		{
			try
			{
				DataLayer.Entities.Product.ImageGallery ImageGallery = await Context.ImageGalleries.Where(I => I.Id == Id).SingleOrDefaultAsync();

				if (ImageGallery == null)
				{
					return DeleteProductImageGalleryResult.Error;
				}

				Context.Remove(ImageGallery);

				await Context.SaveChangesAsync();

				return DeleteProductImageGalleryResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return DeleteProductImageGalleryResult.Error;
				#endregion
			}
		}
		#endregion
		#endregion
	}
}
