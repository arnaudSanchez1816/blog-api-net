namespace BlogCms.Converters
{
    using System.Globalization;
    using System.Windows.Data;
    using System.Windows.Media;

    public class DiameterAndThicknessToStrokeDashArrayConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length < 2 || !double.TryParse(values[0].ToString(), out double diameter) ||
                !double.TryParse(values[1].ToString(), out double thickness))
            {
                return new DoubleCollection { 0 };
            }

            double circumference = Math.PI * (diameter - thickness);
            double lineLength = circumference * 0.75;
            double gapLength = circumference - lineLength;

            return new DoubleCollection
            {
                lineLength / thickness,
                gapLength / thickness
            };
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}