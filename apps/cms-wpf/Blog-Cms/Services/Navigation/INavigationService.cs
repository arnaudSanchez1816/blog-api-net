namespace BlogCms.Services.Navigation
{
	using ViewModels;

	public interface INavigationService
	{
		ViewModelBase? CurrentViewModel { get; }
		bool CanGoBack { get; }
		event Action<ViewModelBase>? CurrentViewModelChanged;

		void SetNavigationRoot<TViewModel>(params object[] parameters) where TViewModel : ViewModelBase;
		void NavigateTo<TViewModel>(params object[] parameters) where TViewModel : ViewModelBase;
		void GoBack();
		void Clear();
	}
}