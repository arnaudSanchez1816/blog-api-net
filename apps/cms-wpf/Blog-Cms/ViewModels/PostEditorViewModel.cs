namespace BlogCms.ViewModels
{
	using System.Windows;
	using Services.WindowService;

	public class PostEditorViewModel : WindowViewModel, ICloseGuard
	{
		public override string Title
		{
			get => "Post editor";
		}

		public bool HasUnsavedChanges
		{
			get => true;
		}

		public PostEditorViewModel(Guid id)
		{
		}

		public Task<bool> ConfirmCloseAsync()
		{
			MessageBoxResult result = MessageBox.Show("Unsaved Changed", "Closing editor", MessageBoxButton.OKCancel);
			return Task.FromResult(result == MessageBoxResult.OK);
		}
	}
}