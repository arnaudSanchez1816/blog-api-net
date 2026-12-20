namespace BlogCms.Views
{
    using System.Windows;
    using ViewModels;
    using Wpf.Ui;

    public partial class MainWindow : Window, IView<MainWindowViewModel>
    {
        public MainWindowViewModel? ViewModel
        {
            get => DataContext as MainWindowViewModel;
        }

        public MainWindow(MainWindowViewModel viewModel, IContentDialogService contentDialogService,
            ISnackbarService snackbarService)
        {
            InitializeComponent();
            DataContext = viewModel;
            contentDialogService.SetDialogHost(RootDialogHost);
            snackbarService.SetSnackbarPresenter(SnackbarPresenter);
        }
    }
}