namespace BlogCms.Services.Navigation
{
    using System.Collections.ObjectModel;
    using ViewModels;

    public interface INavigationService
    {
        NavigationPageViewModel? CurrentViewModel { get; }
        public ReadOnlyObservableCollection<NavigationPageViewModel> History { get; }
        bool CanGoBack { get; }
        event Action<NavigationPageViewModel>? CurrentViewModelChanged;
        event Action<NavigationPageViewModel>? NavigationRootChanged;

        void SetNavigationRoot<TViewModel>(params object[] parameters) where TViewModel : NavigationPageViewModel;
        void NavigateTo<TViewModel>(params object[] parameters) where TViewModel : NavigationPageViewModel;
        void GoBack();
        void GoBackTo(NavigationPageViewModel target);
        void Clear();
    }
}