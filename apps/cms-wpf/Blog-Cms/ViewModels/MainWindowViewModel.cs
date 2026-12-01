namespace BlogCms.ViewModels;

using Services.Navigation;

public  class MainWindowViewModel : ViewModelBase
{
    private readonly INavigationService _navigationService;
    
    public ViewModelBase? CurrentViewModel => _navigationService.CurrentViewModel;

    public MainWindowViewModel(INavigationService navigationService)
    {
        _navigationService = navigationService;
        _navigationService.CurrentViewModelChanged += OnCurrentViewModelChanged;
        _navigationService.NavigateTo<PostsViewModel>();
    }

    private void OnCurrentViewModelChanged(ViewModelBase viewModel)
    {
        OnPropertyChanged(nameof(CurrentViewModel));
    }

    public override void Dispose()
    {
        _navigationService.CurrentViewModelChanged -= OnCurrentViewModelChanged;
        base.Dispose();
    }
}
