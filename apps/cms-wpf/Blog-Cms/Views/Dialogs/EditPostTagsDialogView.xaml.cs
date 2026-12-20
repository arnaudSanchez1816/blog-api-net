namespace BlogCms.Views.Dialogs
{
    using System.Windows.Controls;
    using ViewModels.Dialogs;

    public partial class EditPostTagsDialogView : UserControl, IView<EditPostTagsDialogViewModel>
    {
        public EditPostTagsDialogViewModel? ViewModel
        {
            get => DataContext as EditPostTagsDialogViewModel;
        }

        public EditPostTagsDialogView()
        {
            InitializeComponent();
        }
    }
}