namespace BlogCms.ViewModels.Factory
{
	using Microsoft.Extensions.DependencyInjection;

	public class ViewModelFactory : IViewModelFactory
	{
		private readonly IServiceProvider _serviceProvider;

		public ViewModelFactory(IServiceProvider serviceProvider)
		{
			_serviceProvider = serviceProvider;
		}

		public TViewModel Create<TViewModel>(params object[] parameters) where TViewModel : ViewModelBase
		{
			return ActivatorUtilities.CreateInstance<TViewModel>(_serviceProvider, parameters);
		}
	}
}