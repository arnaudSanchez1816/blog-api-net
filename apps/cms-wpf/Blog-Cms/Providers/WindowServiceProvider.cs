namespace BlogCms.Providers
{
    using Services.DialogService;

    public class WindowServiceProvider : IServiceProvider
    {
        private readonly IServiceProvider _inner;
        private readonly IDialogService _dialogService;

        public WindowServiceProvider(IServiceProvider inner, IDialogService dialogService)
        {
            _inner = inner;
            _dialogService = dialogService;
        }

        public object? GetService(Type serviceType)
        {
            return serviceType == typeof(IDialogService) ? _dialogService : _inner.GetService(serviceType);
        }
    }
}