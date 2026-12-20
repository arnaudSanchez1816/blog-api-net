namespace BlogCms.Views
{
    using System.Windows.Controls;
    using ViewModels;

    public partial class CreatePostView : UserControl, IView<CreatePostViewModel>
    {
        public CreatePostViewModel? ViewModel
        {
            get => DataContext as CreatePostViewModel;
        }

        public CreatePostView()
        {
            InitializeComponent();
        }
    }
}