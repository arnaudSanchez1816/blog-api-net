namespace BlogCms.Views
{
    using ViewModels;
    using Wpf.Ui;
    using Wpf.Ui.Controls;

    public partial class MainWindow : FluentWindow, IView<MainWindowViewModel>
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