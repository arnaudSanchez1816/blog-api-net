namespace BlogCms.Views.Dialogs
{
    using System.Windows.Controls;
    using ViewModels.Dialogs;

    public partial class EditPostTitleDialogView : UserControl, IView<EditPostTitleDialogViewModel>
    {
        public EditPostTitleDialogView()
        {
            InitializeComponent();
        }

        public EditPostTitleDialogViewModel? ViewModel
        {
            get => DataContext as EditPostTitleDialogViewModel;
        }
    }
}