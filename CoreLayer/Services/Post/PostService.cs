using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using CoreLayer.Utilities;
using CoreLayer.ViewModels.Filter;
using CoreLayer.ViewModels.Post;
using CoreLayer.Software;

namespace CoreLayer.Services.Post
{
	public class PostService : IPostService
	{
		#region (Dependency Injection)
		private readonly DataLayer.Context.ApplicationContext Context;
		public PostService(DataLayer.Context.ApplicationContext Context)
		{
			this.Context = Context;
		}
		#endregion

		#region (Get Post)
		#region (By Id)
		#region (Async)
		public async Task<DataLayer.Entities.Posts.Post> GetPostByIdAsync(int Id)
		{
			try
			{
				DataLayer.Entities.Posts.Post Post = await Context.Posts.Where(P => P.Id == Id).SingleOrDefaultAsync();

				return Post;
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
		public DataLayer.Entities.Posts.Post GetPostByIdSync(int Id)
		{
			try
			{
				DataLayer.Entities.Posts.Post Post = Context.Posts.Where(P => P.Id == Id).SingleOrDefault();

				return Post;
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

		#region (By Slug)
		public async Task<DataLayer.Entities.Posts.Post> GetPostBySlugAsync(string Slug)
		{
			try
			{
				DataLayer.Entities.Posts.Post Post = await Context.Posts.Where(P => P.Slug == Slug).SingleOrDefaultAsync();

				return Post;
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

		#region (Get Posts)
		public PostFilterViewModel GetPostsByFilter(PostFilterViewModel PostFilterViewModel)
		{
			var Query = Context.Posts.Where(P => !P.Removed).OrderByDescending(P => P.CreatedDate).AsQueryable();

			PostFilterViewModel.Build(Query.Count()).SetEntities(Query);

			return PostFilterViewModel;
		}

		public async Task<List<DataLayer.Entities.Posts.Post>> GetPostsAsync()
		{
			try
			{
				List<DataLayer.Entities.Posts.Post> Posts = await Context.Posts.ToListAsync();

				return Posts;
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
		public async Task<AddPostResult> AddPostAsync(AddPostViewModel AddPostViewModel)
		{
			try
			{
				DataLayer.Entities.Posts.Post ExistSlug = await GetPostBySlugAsync(AddPostViewModel.Slug);

				if (ExistSlug != null)
				{
					return AddPostResult.SlugIsExist;
				}

				DataLayer.Entities.Posts.Post Post = new DataLayer.Entities.Posts.Post();

				#region (Add Post)
				Post.Title = AddPostViewModel.Title.Trim();
				Post.Slug = AddPostViewModel.Slug.ToSlug();
				Post.ShortDescription = AddPostViewModel.ShortDescription.Trim();
				Post.Description = AddPostViewModel.Description;
				Post.Visit = 0;

				Post.MetaTitle = AddPostViewModel.MetaTitle.Trim();
				Post.MetaDescription = AddPostViewModel.MetaDescription.Trim();
				Post.MetaKeyWords = AddPostViewModel.MetaKeyWords.Trim();

                #region (Add Image To Server)
                Post.ImageName = Guid.NewGuid().ToString("N") + Path.GetExtension(AddPostViewModel.Image.FileName);

                AddPostViewModel.Image.AddImageToServer(Post.ImageName, FilePath.PostImageUploadPath, 250, 250, FilePath.PostImageThumbUploadPath);
				#endregion

				Post.CreatedBy = "ADMIN";
				Post.CreatedDate = DateTime.Now;

				Context.Posts.Add(Post);

				await Context.SaveChangesAsync();
				#endregion

				return AddPostResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return AddPostResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Edit)
		public async Task<EditPostResult> EditPostAsync(EditPostViewModel EditPostViewModel)
		{
			try
			{
				DataLayer.Entities.Posts.Post Post = await GetPostByIdAsync(EditPostViewModel.Id);

				if (Post == null)
				{
					#region (Post Not Found)
					return EditPostResult.NotFound;
					#endregion
				}

				DataLayer.Entities.Posts.Post ExistSlug = await GetPostBySlugAsync(EditPostViewModel.Slug);

				if (ExistSlug != null && ExistSlug.Id != Post.Id)
				{
					return EditPostResult.SlugIsExist;
				}

				#region (Edit Post)
				Post.Title = EditPostViewModel.Title.Trim();
				Post.Slug = EditPostViewModel.Slug.ToSlug();
				Post.ShortDescription = EditPostViewModel.ShortDescription.Trim();
				Post.Description = EditPostViewModel.Description;

				if (EditPostViewModel.NewImage != null)
				{
					#region (Delete Old Image)
					var ImagePath = Path.Combine(Directory.GetCurrentDirectory(), FilePath.PostImageUploadPath, Post.ImageName);
					var ImageThumbPath = Path.Combine(Directory.GetCurrentDirectory(), FilePath.PostImageThumbUploadPath, Post.ImageName);

					if (File.Exists(ImagePath) && File.Exists(ImageThumbPath))
					{
						File.Delete(ImageThumbPath);
						File.Delete(ImagePath);
					}
					#endregion

					Post.ImageName = Guid.NewGuid().ToString("N") + Path.GetExtension(EditPostViewModel.NewImage.FileName);

					#region (Add New Image)
					EditPostViewModel.NewImage.AddImageToServer(Post.ImageName, FilePath.PostImageUploadPath, 250, 250, FilePath.PostImageThumbUploadPath);
					#endregion
				}

				Post.MetaTitle = EditPostViewModel.MetaTitle.Trim();
				Post.MetaDescription = EditPostViewModel.MetaDescription.Trim();
				Post.MetaKeyWords = EditPostViewModel.MetaKeyWords.Trim();
				Post.Modified = true;
				Post.ModifiedBy = "ADMIN";

				await Context.SaveChangesAsync();
				#endregion

				return EditPostResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return EditPostResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Delete)
		public async Task<DeletePostResult> DeletePostAsync(int Id)
		{
			try
			{
				DataLayer.Entities.Posts.Post Post = await GetPostByIdAsync(Id);

				if (Post == null)
				{
					return DeletePostResult.NotFound;
				}

				if (!Post.Removed)
				{
					return DeletePostResult.CanNotRemove;
				}

				Context.Posts.Remove(Post);

				await Context.SaveChangesAsync();

				return DeletePostResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return DeletePostResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Remove)
		public async Task<RemovePostResult> RemovePostAsync(int Id)
		{
			try
			{
				DataLayer.Entities.Posts.Post Post = await GetPostByIdAsync(Id);

				if (Post == null)
				{
					return RemovePostResult.NotFound;
				}

				Post.Removed = true;
				Post.RemovedBy = "ADMIN";

				Context.Posts.Update(Post);

				await Context.SaveChangesAsync();

				return RemovePostResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return RemovePostResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Restore)
		public async Task<RestorePostResult> RestorePostAsync(int Id)
		{
			try
			{
				DataLayer.Entities.Posts.Post Post = await GetPostByIdAsync(Id);

				if (Post == null)
				{
					return RestorePostResult.NotFound;
				}

				Post.Removed = false;
				Post.RemovedBy = null;

				Context.Posts.Update(Post);

				await Context.SaveChangesAsync();

				return RestorePostResult.Success;
			}
			catch (Exception Exception)
			{
				#region (Run Time Error)
				Log.AddError(Exception.Message);

				return RestorePostResult.Error;
				#endregion
			}
		}
		#endregion

		#region (Update Post Visit)
		public void UpdatePostVisit(int Id)
		{
			try
			{
				DataLayer.Entities.Posts.Post Post = GetPostByIdSync(Id);

				if (Post != null)
				{
					Post.Visit++;

					Context.Posts.Update(Post);

					Context.SaveChanges();
				}
			}
			catch
			{

			}
		}
		#endregion
	}
}
