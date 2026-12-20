namespace BlogCms.Controls.LoadingSpinner
{
    using System.Windows;
    using System.Windows.Controls;
    using System.Windows.Media;
    using System.Windows.Media.Animation;

    public class LoadingSpinner : Control
    {
        private const string PART_ROTATION = "PART_Rotation";

        public static readonly DependencyProperty IsLoadingProperty = DependencyProperty.Register(
            nameof(IsLoading),
            typeof(bool),
            typeof(LoadingSpinner),
            new PropertyMetadata(false)
            {
                PropertyChangedCallback = OnIsLoadingPropertyChanged
            });

        public static readonly DependencyProperty DiameterProperty = DependencyProperty.Register(
            nameof(Diameter),
            typeof(double),
            typeof(LoadingSpinner),
            new PropertyMetadata(100d));

        public static readonly DependencyProperty ThicknessProperty = DependencyProperty.Register(
            nameof(Thickness),
            typeof(double),
            typeof(LoadingSpinner),
            new PropertyMetadata(1d));

        public static readonly DependencyProperty ColorProperty = DependencyProperty.Register(
            nameof(Color),
            typeof(Brush),
            typeof(LoadingSpinner),
            new PropertyMetadata(Brushes.Black));

        public static readonly DependencyProperty SpeedProperty = DependencyProperty.Register(
            nameof(Speed),
            typeof(int),
            typeof(LoadingSpinner),
            new PropertyMetadata(360)
            {
                PropertyChangedCallback = OnSpeedPropertyChanged
            });

        private RotateTransform? _rotation;

        public bool IsLoading
        {
            get => (bool)GetValue(IsLoadingProperty);
            set => SetValue(IsLoadingProperty, value);
        }

        public double Diameter
        {
            get => (double)GetValue(DiameterProperty);
            set => SetValue(DiameterProperty, value);
        }

        public double Thickness
        {
            get => (double)GetValue(ThicknessProperty);
            set => SetValue(ThicknessProperty, value);
        }

        public Brush Color
        {
            get => (Brush)GetValue(ColorProperty);
            set => SetValue(ColorProperty, value);
        }

        public int Speed
        {
            get => (int)GetValue(SpeedProperty);
            set => SetValue(SpeedProperty, value);
        }

        static LoadingSpinner()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(LoadingSpinner),
                new FrameworkPropertyMetadata(typeof(LoadingSpinner)));
        }

        private static void OnSpeedPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            LoadingSpinner loadingSpinner = (LoadingSpinner)d;
            loadingSpinner.UpdateRotation();
        }

        private static void OnIsLoadingPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            LoadingSpinner loadingSpinner = (LoadingSpinner)d;
            loadingSpinner.UpdateRotation();
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            _rotation = GetTemplateChild(PART_ROTATION) as RotateTransform;
            UpdateRotation();
        }

        private void UpdateRotation()
        {
            if (_rotation == null)
            {
                return;
            }

            if (!IsLoading || Speed <= 0d)
            {
                // Stop the rotation animation
                _rotation.BeginAnimation(RotateTransform.AngleProperty, null);
                return;
            }

            DoubleAnimation rotationAnimation = new DoubleAnimation
            {
                From = 0d,
                To = 360d,
                Duration = new Duration(TimeSpan.FromSeconds(360d / Speed)),
                RepeatBehavior = RepeatBehavior.Forever
            };
            _rotation.BeginAnimation(RotateTransform.AngleProperty, rotationAnimation);
        }
    }
}