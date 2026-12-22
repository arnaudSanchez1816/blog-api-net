namespace BlogCms.Providers
{
    using Services.DialogService;
    using Services.NotificationService;

    public class WindowServiceProvider : IServiceProvider
    {
        private readonly IDialogService _dialogService;
        private readonly IServiceProvider _inner;
        private readonly INotificationService _notificationService;

        public WindowServiceProvider(IServiceProvider inner, IDialogService dialogService,
            INotificationService notificationService)
        {
            _inner = inner;
            _dialogService = dialogService;
            _notificationService = notificationService;
        }

        public object? GetService(Type serviceType)
        {
            if (serviceType == typeof(INotificationService))
            {
                return _notificationService;
            }

            if (serviceType == typeof(IDialogService))
            {
                return _dialogService;
            }

            return _inner.GetService(serviceType);
        }
    }
}