using CoreLayer.ViewModels.Slider;
using DataLayer.Entities.Sliders;
using System.Collections.Generic;

namespace CoreLayer.Mappers.Sliders
{
	public class SliderMapper
	{
		public static EditSliderViewModel SliderMapToEditSliderViewModel(DataLayer.Entities.Sliders.Slider Slider)
		{
			return new EditSliderViewModel()
			{
				Id = Slider.Id,
				ImageName = Slider.ImageName,
				ImageAlt = Slider.ImageAlt,
				Link = Slider.Link,
				Type = Slider.Type,
				Text = Slider.Text,
				Active = Slider.Active,
			};
		}

		public static List<SlidersForShow> SliderMapToSlidersForShow(List<DataLayer.Entities.Sliders.Slider> Sliders)
		{
			if (Sliders == null || Sliders != null && Sliders.Count < 0)
			{
				return null;
			}

			List<SlidersForShow> SlidersForShow = new List<SlidersForShow>();

			for (int Index = 0; Index < Sliders.Count; Index++)
			{
				SlidersForShow SliderForShow = new SlidersForShow()
				{
					ImageName = Sliders[Index].ImageName,
					ImageAlt = Sliders[Index].ImageAlt,
					Link = Sliders[Index].Link,
					Type = Sliders[Index].Type,
					Text = Sliders[Index].Text,
					Active = Sliders[Index].Active,
				};

				SlidersForShow.Add(SliderForShow);
			}

			return SlidersForShow;
		}
	}
}
