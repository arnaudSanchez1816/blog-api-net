namespace BlogCms.Views
{
	using System.Windows;
	using ViewModels;

	public partial class MainWindow : Window
	{
		public MainWindow(MainWindowViewModel viewModel)
		{
			InitializeComponent();
			DataContext = viewModel;
		}
	}
}