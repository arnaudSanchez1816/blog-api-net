namespace BlogCms.ViewModels.Factory
{
    using Services.DialogService;
    using Services.NotificationService;

    public interface IViewModelFactory
    {
        TViewModel Create<TViewModel>(params object[] parameters) where TViewModel : ViewModelBase;

        TViewModel CreateForWindow<TViewModel>(IDialogService dialogService, INotificationService notificationService,
            params object[] parameters)
            where TViewModel : WindowViewModel;
    }
}