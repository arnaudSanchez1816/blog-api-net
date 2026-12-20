namespace BlogCms.ViewModels
{
    using System.Collections.ObjectModel;
    using CommunityToolkit.Mvvm.Input;
    using Services.Navigation;

    public partial class BreadcrumbViewModel : ViewModelBase
    {
        private readonly INavigationService _navigationService;

        public BreadcrumbViewModel(INavigationService navigationService)
        {
            _navigationService = navigationService;
        }

        public ReadOnlyObservableCollection<NavigationPageViewModel> Items
        {
            get => _navigationService.History;
        }

        [RelayCommand(CanExecute = nameof(CanExecuteNavigateTo))]
        private void NavigateTo(NavigationPageViewModel item)
        {
            _navigationService.GoBackTo(item);
        }

        private bool CanExecuteNavigateTo(NavigationPageViewModel? viewModel)
        {
            return viewModel != null;
        }
    }
}