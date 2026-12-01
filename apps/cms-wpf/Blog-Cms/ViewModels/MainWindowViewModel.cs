using CommunityToolkit.Mvvm.ComponentModel;

namespace BlogCms.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial ViewModelBase? CurrentViewModel { get; private set; }

    public MainWindowViewModel(PostsViewModel postsViewModel)
    {
        CurrentViewModel = postsViewModel;
    }
}
