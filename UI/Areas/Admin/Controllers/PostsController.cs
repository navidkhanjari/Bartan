using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace UI.Areas.Admin.Controllers
{
	public class PostsController : BaseController
	{
		#region (Dependency Injection)
		private readonly CoreLayer.Services.Post.IPostService IPostService;
		public PostsController(CoreLayer.Services.Post.IPostService IPostService)
		{
			this.IPostService = IPostService;
		}
		#endregion

		#region (Index)
		#region (Get)
		[HttpGet("Admin/Posts")]
		public async Task<IActionResult> Index()
		{
			List<DataLayer.Entities.Posts.Post> Posts = await IPostService.GetPostsAsync();

			return View(Posts);
		}
		#endregion
		#endregion

		#region (Add)
		#region (Get)
		[HttpGet("Admin/Posts/Add")]
		public IActionResult AddPost()
		{
			return View();
		}
		#endregion

		#region (Post)
		[HttpPost("Admin/Posts/Add")]
		public async Task<IActionResult> AddPost(CoreLayer.ViewModels.Post.AddPostViewModel AddPostViewModel)
		{
			if (!ModelState.IsValid)
			{
				#region (Client Side Error)
				return View(AddPostViewModel);
				#endregion
			}

			CoreLayer.ViewModels.Post.AddPostResult Result = await IPostService.AddPostAsync(AddPostViewModel);

			switch (Result)
			{
				#region (Add Post Result)
				case CoreLayer.ViewModels.Post.AddPostResult.Error:
					ErrorAlert("ثبت پست با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Post.AddPostResult.SlugIsExist:
					ErrorAlert("اسلاگ تکراری است!");
					break;
				case CoreLayer.ViewModels.Post.AddPostResult.Success:
					SuccessAlert("ثبت پست با موفقیت انجام شد.");

					return RedirectToAction("Index");
					#endregion
			}

			return View(AddPostViewModel);
		}
		#endregion
		#endregion

		#region (Edit)
		#region (Get)
		[HttpGet("Admin/Posts/Edit/{Id}")]
		public IActionResult EditPost(int Id)
		{
			DataLayer.Entities.Posts.Post Post = IPostService.GetPostByIdSync(Id);

			if (Post == null)
			{
				#region (Post Not Found)
				return NotFound();
				#endregion
			}

			CoreLayer.ViewModels.Post.EditPostViewModel EditPostViewModel = CoreLayer.Mappers.Posts.PostMapper.PostMapToEditPostViewModel(Post);

			return View(EditPostViewModel);
		}
		#endregion

		#region (Post)
		[HttpPost("Admin/Posts/Edit/{Id}")]
		public async Task<IActionResult> EditPost(CoreLayer.ViewModels.Post.EditPostViewModel EditPostViewModel)
		{
			if (!ModelState.IsValid)
			{
				#region (Client Side Error)
				return View(EditPostViewModel);
				#endregion
			}

			CoreLayer.ViewModels.Post.EditPostResult Result = await IPostService.EditPostAsync(EditPostViewModel);

			switch (Result)
			{
				#region (Edit Post Result)
				case CoreLayer.ViewModels.Post.EditPostResult.Error:
					ErrorAlert("ویرایش پست با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Post.EditPostResult.Success:
					SuccessAlert("ویرایش پست با موفقیت انجام شد.");

					return RedirectToAction("Index");
					#endregion
			}

			return View(EditPostViewModel);
		}
		#endregion
		#endregion

		#region (Delete)
		#region (Post)
		[HttpPost("Admin/Posts/Delete/{Id}")]
		public async Task<IActionResult> DeletePost(int Id)
		{
			CoreLayer.ViewModels.Post.DeletePostResult Result = await IPostService.DeletePostAsync(Id);

			switch (Result)
			{
				#region (Result)
				case CoreLayer.ViewModels.Post.DeletePostResult.Error:
					ErrorAlert("حذف پست با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Post.DeletePostResult.NotFound:
					ErrorAlert("پستی یافت نشد!");
					break;
				case CoreLayer.ViewModels.Post.DeletePostResult.CanNotRemove:
					ErrorAlert("پست به صورت منطقی حذف نشده است!");
					break;
				case CoreLayer.ViewModels.Post.DeletePostResult.Success:
					SuccessAlert("حذف پست با موفقیت انجام شد.");
					break;
					#endregion
			}

			return RedirectToAction("Index");
		}
		#endregion
		#endregion

		#region (Remove)
		#region (Post)
		[HttpPost("Admin/Posts/Remove/{Id}")]
		public async Task<IActionResult> RemovePost(int Id)
		{
			CoreLayer.ViewModels.Post.RemovePostResult Result = await IPostService.RemovePostAsync(Id);

			switch (Result)
			{
				#region (Result)
				case CoreLayer.ViewModels.Post.RemovePostResult.Error:
					ErrorAlert("حذف پست با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Post.RemovePostResult.NotFound:
					ErrorAlert("پستی یافت نشد!");
					break;
				case CoreLayer.ViewModels.Post.RemovePostResult.Success:
					SuccessAlert("حذف پست با موفقیت انجام شد.");

					return RedirectToAction("DetailPost", new { Id });
					#endregion
			}

			return RedirectToAction("Index");
		}
		#endregion
		#endregion

		#region (Restore)
		#region (Post)
		[HttpPost("Admin/Posts/Restore/{Id}")]
		public async Task<IActionResult> RestorePost(int Id)
		{
			CoreLayer.ViewModels.Post.RestorePostResult Result = await IPostService.RestorePostAsync(Id);

			switch (Result)
			{
				#region (Result)
				case CoreLayer.ViewModels.Post.RestorePostResult.Error:
					ErrorAlert("بازیابی پست با خطا مواجه شد!");
					break;
				case CoreLayer.ViewModels.Post.RestorePostResult.NotFound:
					ErrorAlert("پستی یافت نشد!");
					break;
				case CoreLayer.ViewModels.Post.RestorePostResult.Success:
					SuccessAlert("بازیابی پست با موفقیت انجام شد.");

					return RedirectToAction("DetailPost", new { Id });
					#endregion
			}

			return RedirectToAction("Index");
		}
		#endregion
		#endregion

		#region (Detail)
		#region (Get)
		[HttpGet("Admin/Posts/Detail/{Id}")]
		public async Task<IActionResult> DetailPost(int Id)
		{
			DataLayer.Entities.Posts.Post Post = await IPostService.GetPostByIdAsync(Id);

			if (Post == null)
			{
				return NotFound();
			}

			return View(Post);
		}
		#endregion
		#endregion
	}
}
