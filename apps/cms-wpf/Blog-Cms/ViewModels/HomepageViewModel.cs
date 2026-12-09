namespace BlogCms.ViewModels
{
	using System.Collections.ObjectModel;
	using BlogApi.Contracts.V1.Requests;
	using BlogApi.Contracts.V1.Requests.Queries;
	using BlogApi.Contracts.V1.Responses;
	using CommunityToolkit.Mvvm.ComponentModel;
	using CommunityToolkit.Mvvm.Input;
	using Factories;
	using Microsoft.Extensions.Logging;
	using PostList;
	using Services.AuthService;
	using Services.BlogApi;
	using Services.Navigation;

	public partial class HomepageViewModel : ViewModelBase, INavigationAware
	{
		private readonly UserSession _userSession;
		private readonly INavigationService _navigationService;
		private readonly ILogger<HomepageViewModel> _logger;

		public PostListViewModel RecentPosts { get; }

		public string Username
		{
			get => _userSession.Username;
		}

		public HomepageViewModel(INavigationService navigationService, IBlogApiClient apiClient,
			ILogger<HomepageViewModel> logger, UserSession userSession, IPostListViewModelFactory postListFactory)
		{
			_navigationService = navigationService;
			_logger = logger;
			_userSession = userSession;
			RecentPosts = postListFactory.Create(apiClient.GetPostsAsync,
				new PostListOptions
				{
					PageSize = 5,
					SortBy = PostSortOption.PublishedAtDescending
				});
		}

		public void OnNavigatedTo()
		{
			RecentPosts.LoadPostsCommand.Execute(null);
		}

		[RelayCommand]
		private void CreateTag()
		{
			_navigationService.NavigateTo<CreateTagViewModel>();
		}

		[RelayCommand]
		private void CreatePost()
		{
			throw new NotImplementedException();
		}

		public override void Dispose()
		{
			RecentPosts.Dispose();
			base.Dispose();
		}

		public enum HomePageState
		{
			Loading,
			Error,
			Loaded
		}
	}
}