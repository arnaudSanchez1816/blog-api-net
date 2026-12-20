namespace BlogCms.ViewModels.Factory
{
    using Microsoft.Extensions.DependencyInjection;
    using Providers;
    using Services.DialogService;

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

        public TViewModel CreateForWindow<TViewModel>(IDialogService dialogService, params object[] parameters)
            where TViewModel : ViewModelBase
        {
            return ActivatorUtilities.CreateInstance<TViewModel>(
                new WindowServiceProvider(_serviceProvider, dialogService),
                parameters);
        }
    }
}