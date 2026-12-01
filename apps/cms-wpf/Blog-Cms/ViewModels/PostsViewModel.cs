namespace BlogCms.ViewModels
{
	using System.Collections.ObjectModel;
	using BlogApi.Contracts.V1.Responses;
	using CommunityToolkit.Mvvm.ComponentModel;

	public partial class PostsViewModel : ViewModelBase
	{
        [ObservableProperty]
        public partial ObservableCollection<PostSummaryResponse> Posts { get; private set; }

        public PostsViewModel()
		{
            Posts = new ObservableCollection<PostSummaryResponse>();
            Posts.Add(new PostSummaryResponse()
			{
				Id = Guid.NewGuid(),
				CommentsCount = 1,
				Description = "Post description",
				Title = "Post title",
				ReadingTime = 1,
				Slug = "post-slug",
				Tags = new List<TagResponse>(),
				Author = new PostAuthorResponse()
				{
					Id = Guid.NewGuid(),
					Name = "Author name"
				},
				PublishedAt = DateTimeOffset.UtcNow
			});
		}
	}
}