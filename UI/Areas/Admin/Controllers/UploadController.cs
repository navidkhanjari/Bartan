using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CoreLayer.Utilities;

namespace UI.Areas.Admin.Controllers
{
	public class UploadController : BaseController
	{
		[Route("/Upload/PostContent")]
		public IActionResult PostContent(IFormFile upload)
		{
			if (upload == null)
			{
				return BadRequest();
			}

			string ImageName = UploadImage.SaveFileAndReturnName(upload, FilePath.PostContentImageUploadPath);
			string Url = FilePath.PostContentImage;

			return Json(new { Uploaded = true, url = Url + ImageName });
		}
	}
}
