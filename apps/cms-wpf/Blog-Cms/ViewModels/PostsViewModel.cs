namespace BlogCms.ViewModels
{
	using System.Collections.ObjectModel;
	using BlogApi.Contracts.V1.Responses;
	using CommunityToolkit.Mvvm.ComponentModel;
	using CommunityToolkit.Mvvm.Input;
	using Services.Navigation;

	public partial class PostsViewModel : ViewModelBase
	{
		private readonly INavigationService _navigationService;
		
        [ObservableProperty]
        public partial ObservableCollection<PostSummaryResponse> Posts { get; private set; }

        public PostsViewModel(INavigationService navigationService)
		{
			_navigationService = navigationService;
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

		[RelayCommand]
		private void OpenPost(PostSummaryResponse postSummary)
		{
			PostResponse postDetails = new PostResponse()
			{
				Id = postSummary.Id,
				Author = postSummary.Author,
				Body = new string('a', 500),
				CommentsCount = postSummary.CommentsCount,
				Description = postSummary.Description,
				PublishedAt = postSummary.PublishedAt,
				ReadingTime = postSummary.ReadingTime,
				Slug = postSummary.Slug,
				Tags = postSummary.Tags,
				Title = postSummary.Title
			};
			_navigationService.NavigateTo<PostContentViewModel>(postDetails);
		}
	}
}