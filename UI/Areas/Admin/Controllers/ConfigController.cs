using AutoMapper;
using CoreLayer.Services.Configs;
using CoreLayer.ViewModels.Config;
using DataLayer.Entities.Configs;
using Microsoft.AspNetCore.Mvc;

namespace UI.Areas.Admin.Controllers
{
	public class ConfigController : BaseController
	{
		#region ( DI )
		protected IConfigService ConfigService { get; }
		protected IMapper Mapper { get; }
		public ConfigController(IConfigService configService, IMapper mapper)
		{
			ConfigService = configService;
			Mapper = mapper;
		}
		#endregion

		#region ( Index )
		[HttpGet]
		public async Task<IActionResult> Index()
		{
			var config = new Config();

			config = await ConfigService.FirstAsync();

            if (config == null)
            {
				config = new Config();
            }

            var model = Mapper.Map<ConfigViewModel>(config);

			return View(model);
		}

		[HttpPost]
		public async Task<IActionResult> Submit(ConfigViewModel configViewModel)
		{
			var config = await ConfigService.FirstAsync();

			if (config == null)
			{
				config = new Config();
				Mapper.Map(configViewModel, config);
				await ConfigService.InsertAsync(config);
			}
			else
			{
				Mapper.Map(configViewModel, config);
				ConfigService.Update(config);
			}

			try
			{
				await ConfigService.SaveChangesAsync();

				SuccessAlert();
			}
			catch
			{
				ErrorAlert();
			}

			return RedirectToAction("Index");
		}
		#endregion

	}
}
