using CoreLayer.ViewModels.Banner;
using System.Collections.Generic;

namespace CoreLayer.Mappers.Banners
{
	public class BannerMapper
	{
		public static EditBannerViewModel BannerMapToEditBannerViewModel(DataLayer.Entities.Banners.Banner Banner)
		{
			return new EditBannerViewModel()
			{
				Id = Banner.Id,
				ImageName = Banner.ImageName,
				ImageAlt = Banner.ImageAlt,
				Link = Banner.Link,
				Position = Banner.Position,
				Text = Banner.Text,
				Active = Banner.Active,
			};
		}

		public static List<BannerForShow> BannersMapToBannersForShow(List<DataLayer.Entities.Banners.Banner> Banners)
		{
			if (Banners == null || Banners != null && Banners.Count < 0)
			{
				return null;
			}

			List<BannerForShow> BannersForShow = new List<BannerForShow>();

			for (int Index = 0; Index < Banners.Count; Index++)
			{
				BannerForShow BannerForShow = new BannerForShow()
				{
					ImageName = Banners[Index].ImageName,
					ImageAlt = Banners[Index].ImageAlt,
					Link = Banners[Index].Link,
					Position = Banners[Index].Position,
					Text = Banners[Index].Text,
					Active = Banners[Index].Active,
				};

				BannersForShow.Add(BannerForShow);
			}

			return BannersForShow;
		}
	}
}
