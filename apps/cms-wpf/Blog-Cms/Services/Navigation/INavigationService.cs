namespace BlogCms.Services.Navigation
{
	using ViewModels;

	public interface INavigationService
	{
		ViewModelBase? CurrentViewModel {get;}
		event Action<ViewModelBase>? CurrentViewModelChanged;
		
		void NavigateTo<TViewModel>(params object[] parameters) where TViewModel : ViewModelBase;
	}
}