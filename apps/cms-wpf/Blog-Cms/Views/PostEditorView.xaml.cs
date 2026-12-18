namespace BlogCms.Views
{
	using System.Windows.Controls;
	using ViewModels;

	public partial class PostEditorView : UserControl, IView<PostEditorViewModel>
	{
		public PostEditorViewModel? ViewModel
		{
			get => DataContext as PostEditorViewModel;
		}

		public PostEditorView()
		{
			InitializeComponent();
		}
	}
}