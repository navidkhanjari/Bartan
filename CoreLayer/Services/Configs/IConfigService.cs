using DataLayer.Entities.Configs;
using DataLayer.Repositories;

namespace CoreLayer.Services.Configs
{
	public interface IConfigService  : IGenericRepository<Config>
	{
		Task<Config?> FirstAsync();
		Task<Config?> GetContactUsDefaultAsync();
	}
}
