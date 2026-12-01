namespace BlogCms.ViewModels
{
	using System.Collections.ObjectModel;
	using BlogApi.Contracts.V1.Responses;
	using CommunityToolkit.Mvvm.ComponentModel;
	using CommunityToolkit.Mvvm.Input;
	using Services.BlogApi;
	using Services.Navigation;

	public partial class PostsViewModel : ViewModelBase
	{
		private readonly INavigationService _navigationService;
		private readonly IBlogApiService _service;

		[ObservableProperty]
		public partial ObservableCollection<PostSummaryResponse> Posts { get; private set; }

		[ObservableProperty]
		public partial string? ErrorMessage { get; private set; }

		public PostsViewModel(INavigationService navigationService, IBlogApiService service)
		{
			_navigationService = navigationService;
			_service = service;
			LoadPostsCommand.Execute(null);
		}

		[RelayCommand]
		private async Task LoadPosts()
		{
			ErrorMessage = null;
			try
			{
				GetPostsResponse getPostsResponse = await _service.GetPostsAsync();
				Posts = new ObservableCollection<PostSummaryResponse>(getPostsResponse.Posts);
			}
			catch (Exception e)
			{
				ErrorMessage = $"Failed to load posts: {e.Message}";
				Console.Error.WriteLine(e);
			}
		}

		[RelayCommand]
		private void OpenPost(PostSummaryResponse postSummary)
		{
			_navigationService.NavigateTo<PostContentViewModel>(postSummary.Slug);
		}
	}
}