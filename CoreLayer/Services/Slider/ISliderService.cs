using CoreLayer.ViewModels.Slider;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CoreLayer.Services.Slider
{
	public interface ISliderService
	{
		Task<List<DataLayer.Entities.Sliders.Slider>> GetSlidersAsync();
		Task<DataLayer.Entities.Sliders.Slider> GetSliderByIdAsync(int Id);
		DataLayer.Entities.Sliders.Slider GetSliderByIdSync(int Id);

		Task<List<DataLayer.Entities.Sliders.Slider>> GetSlidersForShowAsync(DataLayer.Entities.Sliders.Type Type, int Take);

		Task<AddSliderResult> AddSliderAsync(AddSliderViewModel AddSliderViewModel);
		Task<EditSliderResult> EditSliderAsync(EditSliderViewModel EditSliderViewModel);
		Task<DeleteSliderResult> DeleteSliderAsync(int Id);
		Task<ActiveSliderResult> ActiveSliderAsync(int Id);
		Task<DeactiveSliderResult> DeactiveSliderAsync(int Id);
	}
}
