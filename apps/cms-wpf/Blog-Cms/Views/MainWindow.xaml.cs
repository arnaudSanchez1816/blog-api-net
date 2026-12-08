namespace BlogCms.Views
{
	using System.Windows;
	using ViewModels;
	using Wpf.Ui;

	public partial class MainWindow : Window
	{
		public MainWindow(MainWindowViewModel viewModel, IContentDialogService contentDialogService)
		{
			InitializeComponent();
			DataContext = viewModel;
			contentDialogService.SetDialogHost(RootDialogHost);
		}
	}
}