using CoreLayer.Utilities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace CoreLayer.Services.Banner
{
	public class BannerService : IBannerService
	{
		#region (Dependency Injection)
		private readonly DataLayer.Context.ApplicationContext Context;
		public BannerService(DataLayer.Context.ApplicationContext Context)
		{
			this.Context = Context;
		}
		#endregion

		#region (Get Banner)
		#region (By Id)
		#region (Async)
		public async Task<DataLayer.Entities.Banners.Banner> GetBannerByIdAsync(int Id)
		{
			try
			{
				DataLayer.Entities.Banners.Banner Banner = await Context.Banners.Where(B => B.Id == Id).SingleOrDefaultAsync();

				return Banner;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}
		#endregion

		#region (Sync)
		public DataLayer.Entities.Banners.Banner GetBannerByIdSync(int Id)
		{
			try
			{
				DataLayer.Entities.Banners.Banner Banner = Context.Banners.Where(B => B.Id == Id).SingleOrDefault();

				return Banner;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}
		#endregion
		#endregion
		#endregion

		#region (Get Banners)
		public async Task<List<DataLayer.Entities.Banners.Banner>> GetBannersAsync()
		{
			try
			{
				List<DataLayer.Entities.Banners.Banner> Banners = await Context.Banners.ToListAsync();

				return Banners;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}
		public async Task<List<DataLayer.Entities.Banners.Banner>> GetBannersForShowAsync(DataLayer.Entities.Banners.Position Position, int Take)
		{
			try
			{
				List<DataLayer.Entities.Banners.Banner> Banners = await Context.Banners
					.Where(B => B.Position == Position && B.Active)
					.OrderBy(B => B.CreatedDate).Take(Take)
					.ToListAsync();

				return Banners;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}
		#endregion

		#region (Add)
		public async Task<ViewModels.Banner.AddBannerResult> AddBannerAsync(ViewModels.Banner.AddBannerViewModel AddBannerViewModel)
		{
			try
			{
				DataLayer.Entities.Banners.Banner Banner = new DataLayer.Entities.Banners.Banner();

				#region (Add Banner)
				Banner.Text = AddBannerViewModel.Text.Trim();
				Banner.Link = AddBannerViewModel.Link.Trim();
				Banner.Position = AddBannerViewModel.Position;
				Banner.Active = AddBannerViewModel.Active;
				Banner.ImageName = Guid.NewGuid().ToString("N") + Path.GetExtension(AddBannerViewModel.Image.FileName);
				Banner.ImageAlt = AddBannerViewModel.ImageAlt.Trim();

				#region (Add Image To Server)
				AddBannerViewModel.Image.AddImageToServer(Banner.ImageName, FilePath.BannerImageUploadPath, 250, 250, FilePath.BannerImageThumbUploadPath);
				#endregion

				Banner.CreatedBy = "ADMIN";
				Banner.CreatedDate = DateTime.Now;

				Context.Banners.Add(Banner);

				await Context.SaveChangesAsync();
				#endregion

				return ViewModels.Banner.AddBannerResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return ViewModels.Banner.AddBannerResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Edit)
		public async Task<ViewModels.Banner.EditBannerResult> EditBannerAsync(ViewModels.Banner.EditBannerViewModel EditBannerViewModel)
		{
			try
			{
				DataLayer.Entities.Banners.Banner Banner = await GetBannerByIdAsync(EditBannerViewModel.Id);

				if (Banner == null)
				{
					#region (Banner Not Found)
					return ViewModels.Banner.EditBannerResult.NotFound;
					#endregion
				}

				#region (Edit Banner)
				Banner.Text = EditBannerViewModel.Text.Trim();
				Banner.Link = EditBannerViewModel.Link.Trim();
				Banner.Position = EditBannerViewModel.Position;
				Banner.Active = EditBannerViewModel.Active;
				Banner.ImageAlt = EditBannerViewModel.ImageAlt.Trim();

				if (EditBannerViewModel.NewImage != null)
				{
					#region (Delete Old Image)
					var ImagePath = Path.Combine(Directory.GetCurrentDirectory(), FilePath.BannerImageUploadPath, Banner.ImageName);
					var ImageThumbPath = Path.Combine(Directory.GetCurrentDirectory(), FilePath.BannerImageThumbUploadPath, Banner.ImageName);

					if (File.Exists(ImagePath) && File.Exists(ImageThumbPath))
					{
						File.Delete(ImageThumbPath);
						File.Delete(ImagePath);
					}
					#endregion

					Banner.ImageName = Guid.NewGuid().ToString("N") + Path.GetExtension(EditBannerViewModel.NewImage.FileName);

					#region (Add New Image)
					EditBannerViewModel.NewImage.AddImageToServer(Banner.ImageName, FilePath.BannerImageUploadPath, 250, 250, FilePath.BannerImageThumbUploadPath);
					#endregion
				}

				Banner.Modified = true;
				Banner.ModifiedBy = "ADMIN";

				await Context.SaveChangesAsync();
				#endregion

				return ViewModels.Banner.EditBannerResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return ViewModels.Banner.EditBannerResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Delete)
		public async Task<ViewModels.Banner.DeleteBannerResult> DeleteBannerAsync(int Id)
		{
			try
			{
				DataLayer.Entities.Banners.Banner Banner = await GetBannerByIdAsync(Id);

				if (Banner == null)
				{
					#region (Banner Not Found)
					return ViewModels.Banner.DeleteBannerResult.NotFound;
					#endregion
				}

				if (Banner.Active)
				{
					#region (Banner Actived)
					return ViewModels.Banner.DeleteBannerResult.Actived;
					#endregion
				}

				Context.Banners.Remove(Banner);

				await Context.SaveChangesAsync();

				return ViewModels.Banner.DeleteBannerResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return ViewModels.Banner.DeleteBannerResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Active)
		public async Task<ViewModels.Banner.ActiveBannerResult> ActiveBannerAsync(int Id)
		{
			try
			{
				DataLayer.Entities.Banners.Banner Banner = await GetBannerByIdAsync(Id);

				if (Banner == null)
				{
					#region (Banner Not Found)
					return ViewModels.Banner.ActiveBannerResult.NotFound;
					#endregion
				}

				Banner.Active = true;

				await Context.SaveChangesAsync();

				return ViewModels.Banner.ActiveBannerResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return ViewModels.Banner.ActiveBannerResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Deactive)
		public async Task<ViewModels.Banner.DeactiveBannerResult> DeactiveBannerAsync(int Id)
		{
			try
			{
				DataLayer.Entities.Banners.Banner Banner = await GetBannerByIdAsync(Id);

				if (Banner == null)
				{
					#region (Banner Not Found)
					return ViewModels.Banner.DeactiveBannerResult.NotFound;
					#endregion
				}

				Banner.Active = false;

				await Context.SaveChangesAsync();

				return ViewModels.Banner.DeactiveBannerResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Software.Log.AddError(Exception.Message);

				return ViewModels.Banner.DeactiveBannerResult.Error;
				#endregion
			}
		}
		#endregion
	}
}
