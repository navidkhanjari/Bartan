using CoreLayer.Software;
using CoreLayer.Utilities;
using CoreLayer.ViewModels.Slider;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace CoreLayer.Services.Slider
{
	public class SliderService : ISliderService
	{
		#region (Dependency Injection)
		private readonly DataLayer.Context.ApplicationContext Context;
		public SliderService(DataLayer.Context.ApplicationContext Context)
		{
			this.Context = Context;
		}
		#endregion

		#region (Get Slider)
		#region (By Id)
		#region (Async)
		public async Task<DataLayer.Entities.Sliders.Slider> GetSliderByIdAsync(int Id)
		{
			try
			{
				DataLayer.Entities.Sliders.Slider Slider = await Context.Sliders.Where(S => S.Id == Id).SingleOrDefaultAsync();

				return Slider;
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
		public DataLayer.Entities.Sliders.Slider GetSliderByIdSync(int Id)
		{
			try
			{
				DataLayer.Entities.Sliders.Slider Slider = Context.Sliders.Where(S => S.Id == Id).SingleOrDefault();

				return Slider;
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

		#region (Get Sliders)
		public async Task<List<DataLayer.Entities.Sliders.Slider>> GetSlidersAsync()
		{
			try
			{
				List<DataLayer.Entities.Sliders.Slider> Sliders = await Context.Sliders.ToListAsync();

				return Sliders;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return null;
				#endregion
			}
		}

		public async Task<List<DataLayer.Entities.Sliders.Slider>> GetSlidersForShowAsync(DataLayer.Entities.Sliders.Type Type, int Take)
		{
			try
			{
				List<DataLayer.Entities.Sliders.Slider> Sliders = await Context.Sliders
					.Where(S => S.Type == Type && S.Active).OrderBy(S => S.CreatedDate).Take(Take)
					.ToListAsync();

				return Sliders;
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
		public async Task<AddSliderResult> AddSliderAsync(AddSliderViewModel AddSliderViewModel)
		{
			try
			{
				DataLayer.Entities.Sliders.Slider Slider = new DataLayer.Entities.Sliders.Slider();

				#region (Add Slider)
				Slider.Text = AddSliderViewModel.Text.Trim();
				Slider.Link = AddSliderViewModel.Link.Trim();
                Slider.SubTitle = AddSliderViewModel.SubTitle.Trim();

                Slider.Type = AddSliderViewModel.Type;
				Slider.Active = AddSliderViewModel.Active;
				Slider.ImageName = Guid.NewGuid().ToString("N") + Path.GetExtension(AddSliderViewModel.Image.FileName);
				Slider.ImageAlt = AddSliderViewModel.ImageAlt.Trim();

				#region (Add Image To Server)
				AddSliderViewModel.Image.AddImageToServer(Slider.ImageName, FilePath.SliderImageUploadPath, 250, 250, FilePath.SliderImageThumbUploadPath);
				#endregion

				Slider.CreatedBy = "ADMIN";
				Slider.CreatedDate = DateTime.Now;

				Context.Sliders.Add(Slider);

				await Context.SaveChangesAsync();
				#endregion

				return AddSliderResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return AddSliderResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Edit)
		public async Task<EditSliderResult> EditSliderAsync(EditSliderViewModel EditSliderViewModel)
		{
			try
			{
				DataLayer.Entities.Sliders.Slider Slider = await GetSliderByIdAsync(EditSliderViewModel.Id);

				if (Slider == null)
				{
					#region (Slider Not Found)
					return EditSliderResult.NotFound;
					#endregion
				}

				#region (Edit Slider)
				Slider.Text = EditSliderViewModel.Text.Trim();
				Slider.SubTitle = EditSliderViewModel.SubTitle.Trim();
                Slider.Link = EditSliderViewModel.Link.Trim();
				Slider.Type = EditSliderViewModel.Type;
				Slider.Active = EditSliderViewModel.Active;
				Slider.ImageAlt = EditSliderViewModel.ImageAlt.Trim();

				if (EditSliderViewModel.NewImage != null)
				{
					#region (Delete Old Image)
					var ImagePath = Path.Combine(Directory.GetCurrentDirectory(), FilePath.SliderImageUploadPath, Slider.ImageName);
					var ImageThumbPath = Path.Combine(Directory.GetCurrentDirectory(), FilePath.SliderImageThumbUploadPath, Slider.ImageName);

					if (File.Exists(ImagePath) && File.Exists(ImageThumbPath))
					{
						File.Delete(ImageThumbPath);
						File.Delete(ImagePath);
					}
					#endregion

					Slider.ImageName = Guid.NewGuid().ToString("N") + Path.GetExtension(EditSliderViewModel.NewImage.FileName);

					#region (Add New Image)
					EditSliderViewModel.NewImage.AddImageToServer(Slider.ImageName, FilePath.SliderImageUploadPath, 250, 250, FilePath.SliderImageThumbUploadPath);
					#endregion
				}

				Slider.Modified = true;
				Slider.ModifiedBy = "ADMIN";

				await Context.SaveChangesAsync();
				#endregion

				return EditSliderResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return EditSliderResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Delete)
		public async Task<DeleteSliderResult> DeleteSliderAsync(int Id)
		{
			try
			{
				DataLayer.Entities.Sliders.Slider Slider = await GetSliderByIdAsync(Id);

				if (Slider == null)
				{
					#region (Slider Not Found)
					return DeleteSliderResult.NotFound;
					#endregion
				}

				if (Slider.Active)
				{
					#region (Slider Actived)
					return DeleteSliderResult.Actived;
					#endregion
				}

				Context.Sliders.Remove(Slider);

				await Context.SaveChangesAsync();

				return DeleteSliderResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return DeleteSliderResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Active)
		public async Task<ActiveSliderResult> ActiveSliderAsync(int Id)
		{
			try
			{
				DataLayer.Entities.Sliders.Slider Slider = await GetSliderByIdAsync(Id);

				if (Slider == null)
				{
					#region (Slider Not Found)
					return ActiveSliderResult.NotFound;
					#endregion
				}

				Slider.Active = true;

				await Context.SaveChangesAsync();

				return ActiveSliderResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return ActiveSliderResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Deactive)
		public async Task<DeactiveSliderResult> DeactiveSliderAsync(int Id)
		{
			try
			{
				DataLayer.Entities.Sliders.Slider Slider = await GetSliderByIdAsync(Id);

				if (Slider == null)
				{
					#region (Slider Not Found)
					return DeactiveSliderResult.NotFound;
					#endregion
				}

				Slider.Active = false;

				await Context.SaveChangesAsync();

				return DeactiveSliderResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return DeactiveSliderResult.Error;
				#endregion
			}
		}
		#endregion
	}
}
