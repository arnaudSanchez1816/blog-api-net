namespace BlogCms.Views
{
	using System.Windows;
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

		private void TextBoxPostBody_OnSelectionChanged(object sender, RoutedEventArgs e)
		{
			int row = TextBoxPostBody.GetLineIndexFromCharacterIndex(TextBoxPostBody.CaretIndex);
			int col = TextBoxPostBody.CaretIndex - TextBoxPostBody.GetCharacterIndexFromLineIndex(row);
			TextBlockCursorPosition.Text = $"Line {row + 1}, Char {col + 1}";
		}
	}
}