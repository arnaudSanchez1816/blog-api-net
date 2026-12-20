namespace BlogCms.ViewModels.Factory
{
    using Services.DialogService;

    public interface IViewModelFactory
    {
        TViewModel Create<TViewModel>(params object[] parameters) where TViewModel : ViewModelBase;

        TViewModel CreateForWindow<TViewModel>(IDialogService dialogService, params object[] parameters)
            where TViewModel : ViewModelBase;
    }
}