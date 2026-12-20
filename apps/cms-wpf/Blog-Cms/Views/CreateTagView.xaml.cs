namespace BlogCms.Views
{
    using System.Windows.Controls;
    using ViewModels;

    public partial class CreateTagView : UserControl, IView<CreateTagViewModel>
    {
        public CreateTagViewModel? ViewModel
        {
            get => DataContext as CreateTagViewModel;
        }

        public CreateTagView()
        {
            InitializeComponent();
        }
    }
}