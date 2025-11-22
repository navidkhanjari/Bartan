using AutoMapper;
using CoreLayer.ViewModels.Config;
using DataLayer.Entities.Configs;

namespace CoreLayer.Mappers.AutoMapper
{
	public class MapperProfile : Profile
	{
		public MapperProfile()
		{
			#region ( Config ) 
			CreateMap<Config, ConfigViewModel>();
			CreateMap<ConfigViewModel, Config>()
				.ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
			#endregion
		}
	}
}
