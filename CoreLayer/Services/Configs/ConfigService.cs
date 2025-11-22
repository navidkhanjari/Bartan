using CoreLayer.Utilities.MemoryCache;
using DataLayer.Context;
using DataLayer.Entities.Configs;
using DataLayer.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace CoreLayer.Services.Configs
{
	public class ConfigService : GenericRepository<Config>, IConfigService
	{
		protected ApplicationContext Context { get; }
		protected IMemoryCache MemoryCache { get; }

		public ConfigService(ApplicationContext context, IMemoryCache memoryCache) : base(context)
		{
			Context = context;
			MemoryCache = memoryCache;
		}

		public async Task<Config?> FirstAsync()
		{
			var model = await Context.Configs.FirstOrDefaultAsync();

			return model;
		}

		public async Task<Config?> GetContactUsDefaultAsync()
		{
			return await MemoryCache.GetOrCreateAsync(MemoryCacheKeys.GetContactUsDefaultAsync, async entry =>
			{
				entry.SlidingExpiration = TimeSpan.FromMinutes(30);
				entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(2);

				return await _context.Configs
					.Select(c => new Config
					{
						ContactUsFollow = c.ContactUsFollow,
						ContactUsIndexPage = c.ContactUsIndexPage,
						Address = c.Address,
						ContactUsMetaDescription = c.ContactUsMetaDescription,
						ContactUsMetaTitle = c.ContactUsMetaTitle,
						ContactUsPageFormSubTitle = c.ContactUsPageFormSubTitle,
						ContactUsPageFormTitle = c.ContactUsPageFormTitle,
						MapLocation = c.MapLocation,
						PhoneNumber = c.PhoneNumber,
						WorkDateTime = c.WorkDateTime,
						TellPhone = c.TellPhone
					})
					.FirstOrDefaultAsync();
			});
		}
	}
}
