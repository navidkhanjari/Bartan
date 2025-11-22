using CoreLayer.ViewModels.Post;

namespace CoreLayer.Mappers.Posts
{
	public class PostMapper
	{
		public static EditPostViewModel PostMapToEditPostViewModel(DataLayer.Entities.Posts.Post Post)
		{
			return new EditPostViewModel()
			{
				Id = Post.Id,
				Title = Post.Title,
				Slug = Post.Slug,
				ShortDescription = Post.ShortDescription,
				Description = Post.Description,
				ImageName = Post.ImageName,
				MetaDescription = Post.MetaDescription,
				MetaTitle = Post.MetaTitle,
				MetaKeyWords = Post.MetaKeyWords,
			};
		}

		public static DetailPostForShow PostMapToDetailPostForShow(DataLayer.Entities.Posts.Post Post)
		{
			return new DetailPostForShow()
			{
				CreatedDate = Post.CreatedDate,
				Description = Post.Description,
				Slug = Post.Slug,
				ImageName = Post.ImageName,
				MetaDescription = Post.MetaDescription,
				MetaKeyWords = Post.MetaKeyWords,
				MetaTitle = Post.MetaTitle,
				ShortDescription = Post.ShortDescription,
				Title = Post.Title,
				Visit = Post.Visit
			};
		}
	}
}
