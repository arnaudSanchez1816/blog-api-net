namespace BlogCms.Views.Dialogs
{
    using System.Windows.Controls;
    using ViewModels.Dialogs;

    public partial class EditTagDialogView : UserControl, IView<EditTagDialogViewModel>
    {
        public EditTagDialogViewModel? ViewModel
        {
            get => DataContext as EditTagDialogViewModel;
        }

        public EditTagDialogView()
        {
            InitializeComponent();
        }
    }
}