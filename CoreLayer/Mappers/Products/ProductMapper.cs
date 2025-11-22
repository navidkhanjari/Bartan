namespace CoreLayer.Mappers.Products
{
	public class ProductMapper
	{
		#region (Products Map To Edit Product ViewModel)
		public static ViewModels.Product.EditProductViewModel ProductsMapToEditProductViewModel(DataLayer.Entities.Product.Product Product)
		{
			return new ViewModels.Product.EditProductViewModel()
			{
				Id = Product.Id,
				CategoryId = Product.SubCategory.CategoryId,
				CategoryName = Product.SubCategory.Category.Name,
				SubCategoryId = Product.SubCategoryId,
				SubCategoryName = Product.SubCategory.Name,
				Title = Product.Title,
				Description = Product.Description,
				Features = Product.Features,
				ImageName = Product.ImageName,
				ImageName2 = Product.ImageName2,
                Code = Product.Code,
				Price = Product.Price,
				Slug = Product.Slug,
				Off = Product.Off,
				OffPrice = Product.OffPrice,
				SpecialSell = Product.SpecialSell,
				MetaDescription = Product.MetaDescription,
				MetaKeyWords = Product.MetaKeyWords,
				MetaTitle = Product.MetaTitle,
				ProductType = Product.ProductType,
				Available = Product.Available,
			};
		}
		#endregion

		#region (Product Sub Map To Edit Product Sub ViewModel)
		public static ViewModels.Product.ProductSub.EditProductSubViewModel ProductSubMapToEditProductSubViewModel(DataLayer.Entities.Product.ProductSub ProductSub)
		{
			return new ViewModels.Product.ProductSub.EditProductSubViewModel()
			{
				Id = ProductSub.Id,
				ProductId = ProductSub.ProductId,
				ColorName = ProductSub.ColorName,
				ColorCode = ProductSub.ColorCode,
				Count = ProductSub.Count,
				NumericSize = ProductSub.NumericSize,
				Size = ProductSub.Size,
			};
		}
		#endregion

		#region (Products Map To Most Visited Products For Show)
		public static List<ViewModels.Product.MostVisitedProductsForShow> ProductsMapToMostVisitedProductsForShow(List<DataLayer.Entities.Product.Product> Products)
		{
			if (Products == null || Products != null && Products.Count < 0)
			{
				return null;
			}

			List<ViewModels.Product.MostVisitedProductsForShow> MostVisitedProductsForShows = new List<ViewModels.Product.MostVisitedProductsForShow>();

			for (int Index = 0; Index < Products.Count; Index++)
			{
				ViewModels.Product.MostVisitedProductsForShow MostVisitedProductsForShow = new ViewModels.Product.MostVisitedProductsForShow()
				{
					Id = Products[Index].Id,
					ImageName = Products[Index].ImageName,
					ImageName2 = Products[Index].ImageName2,
                    Title = Products[Index].Title,
					Price = Products[Index].Price,
					Slug = Products[Index].Slug,
					OffPrice = Products[Index].OffPrice,
					Visit = Products[Index].Visit,
					Off = Products[Index].Off,
					SellCount = Products[Index].SellCount,
					SpecialSell = Products[Index].SpecialSell,
				};

				if (Products[Index].CreatedDate.Day == DateTime.Now.Day)
				{
					MostVisitedProductsForShow.New = true;
				}

				MostVisitedProductsForShows.Add(MostVisitedProductsForShow);
			}

			return MostVisitedProductsForShows;
		}
		#endregion

		#region (Products Map To Most Selling Products For Show)
		public static List<ViewModels.Product.MostSellingProductsForShow> ProductsMapToMostSellingProductsForShow(List<DataLayer.Entities.Product.Product> Products)
		{
			if (Products == null || Products != null && Products.Count < 0)
			{
				return null;
			}

			List<ViewModels.Product.MostSellingProductsForShow> MostSellingProductsForShows = new List<ViewModels.Product.MostSellingProductsForShow>();

			for (int Index = 0; Index < Products.Count; Index++)
			{
				ViewModels.Product.MostSellingProductsForShow MostSellingProductsForShow = new ViewModels.Product.MostSellingProductsForShow()
				{
					Id = Products[Index].Id,
					ImageName = Products[Index].ImageName,
					ImageName2 = Products[Index].ImageName2,
                    Title = Products[Index].Title,
					Price = Products[Index].Price,
					Slug = Products[Index].Slug,
					OffPrice = Products[Index].OffPrice,
					Visit = Products[Index].Visit,
					Off = Products[Index].Off,
					SellCount = Products[Index].SellCount,
					SpecialSell = Products[Index].SpecialSell,
				};

				MostSellingProductsForShows.Add(MostSellingProductsForShow);
			}

			return MostSellingProductsForShows;
		}
		#endregion

		#region (Product Map To Detail Product For Show)
		public static ViewModels.Product.DetailProductForShow ProductMapToDetailProductForShow(DataLayer.Entities.Product.Product Product)
		{
			return new ViewModels.Product.DetailProductForShow()
			{
				Id = Product.Id,
				Title = Product.Title,
				Description = Product.Description,
				ShortDescription = Product.ShortDescription,
				Features = Product.Features,
				SubCategoryId = Product.SubCategoryId,
				Price = Product.Price,
				ImageName = Product.ImageName,
                ImageName2 = Product.ImageName2,
                OffPrice = Product.OffPrice,
				Off = Product.Off,
				Code = Product.Code,
				MetaDescription = Product.MetaDescription,
				MetaKeyWords = Product.MetaKeyWords,
				MetaTitle = Product.MetaTitle,
				Visit = Product.Visit,
				SpecialSell = Product.SpecialSell,
				Slug = Product.Slug,
				SellCount = Product.SellCount,
				CreatedDate = Product.CreatedDate,
			};
		}
		#endregion

		#region (Products Map To Recent Products For Show)
		public static List<ViewModels.Product.RecentProductForShow> ProductsMapToRecentProductForShowForShow(List<DataLayer.Entities.Product.Product> Products)
		{
			if (Products == null || Products != null && Products.Count < 0)
			{
				return null;
			}

			List<ViewModels.Product.RecentProductForShow> RecentProductForShows = new List<ViewModels.Product.RecentProductForShow>();

			for (int Index = 0; Index < Products.Count; Index++)
			{
				ViewModels.Product.RecentProductForShow MostVisitedProductsForShow = new ViewModels.Product.RecentProductForShow()
				{
					Id = Products[Index].Id,
					ImageName = Products[Index].ImageName,
					ImageName2 = Products[Index].ImageName2,
                    Title = Products[Index].Title,
					Price = Products[Index].Price,
					Slug = Products[Index].Slug,
					OffPrice = Products[Index].OffPrice,
					Off = Products[Index].Off,
					SellCount = Products[Index].SellCount,
					SpecialSell = Products[Index].SpecialSell,
				};

				RecentProductForShows.Add(MostVisitedProductsForShow);
			}

			return RecentProductForShows;
		}
		#endregion
	}
}
