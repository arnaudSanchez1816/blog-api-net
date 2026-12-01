namespace BlogCms.Services.Navigation
{
	using Microsoft.Extensions.DependencyInjection;
	using ViewModels;

	public class NavigationService : INavigationService
	{
		private readonly IServiceProvider _serviceProvider;
		
		public ViewModelBase? CurrentViewModel
		{
			get;
			private set;
		}

		public event Action<ViewModelBase>? CurrentViewModelChanged;
		
		public NavigationService(IServiceProvider serviceProvider)
		{
			_serviceProvider = serviceProvider;
		}

		public void NavigateTo<TViewModel>(params object[] parameters) where TViewModel : ViewModelBase
		{
			CurrentViewModel?.Dispose();
			CurrentViewModel = ActivatorUtilities.CreateInstance<TViewModel>(_serviceProvider, parameters);
			CurrentViewModelChanged?.Invoke(CurrentViewModel);
		}
	}
}