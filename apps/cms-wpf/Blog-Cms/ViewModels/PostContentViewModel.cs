namespace BlogCms.ViewModels
{
	using BlogApi.Contracts.V1.Responses;
	using CommunityToolkit.Mvvm.Input;
	using Services.Navigation;

	public partial class PostContentViewModel : ViewModelBase
	{
		private readonly INavigationService _navigationService;
		private readonly PostResponse _postDetails;

		public string Title => _postDetails.Title;
		public string Body => _postDetails.Body;
		public string PublicationDate => _postDetails.PublishedAt?.ToString("d") ?? "Unpublished";
		public string ReadingTime => $"{_postDetails.ReadingTime} min read"; 
		
		public PostContentViewModel(INavigationService navigationService, PostResponse postDetails)
		{
			_postDetails = postDetails;
			_navigationService = navigationService;
		}

		[RelayCommand]
		private void GoBack()
		{
			_navigationService.NavigateTo<PostsViewModel>();
		}
	}
}