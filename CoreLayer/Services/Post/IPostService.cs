using CoreLayer.ViewModels.Filter;
using CoreLayer.ViewModels.Post;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CoreLayer.Services.Post
{
	public interface IPostService
	{
		PostFilterViewModel GetPostsByFilter(PostFilterViewModel PostFilterViewModel);
		Task<List<DataLayer.Entities.Posts.Post>> GetPostsAsync();
		Task<DataLayer.Entities.Posts.Post> GetPostByIdAsync(int Id);
		DataLayer.Entities.Posts.Post GetPostByIdSync(int Id);
		Task<DataLayer.Entities.Posts.Post> GetPostBySlugAsync(string Slug);

		Task<AddPostResult> AddPostAsync(AddPostViewModel AddPostViewModel);
		Task<EditPostResult> EditPostAsync(EditPostViewModel EditPostViewModel);
		Task<DeletePostResult> DeletePostAsync(int Id);
		Task<RemovePostResult> RemovePostAsync(int Id);
		Task<RestorePostResult> RestorePostAsync(int Id);

		void UpdatePostVisit(int Id);
	}
}
