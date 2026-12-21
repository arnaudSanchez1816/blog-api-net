namespace BlogCms.Converters
{
    using System.Globalization;
    using System.Windows.Data;
    using System.Windows.Markup;

    // https://stackoverflow.com/a/73130781
    public class RadioButtonValueConverter : MarkupExtension, IValueConverter
    {
        public RadioButtonValueConverter(object optionValue)
        {
            OptionValue = optionValue;
        }

        public object OptionValue { get; }

        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value != null && value.Equals(OptionValue);
        }

        public object ConvertBack(object? isChecked, Type targetType, object? parameter, CultureInfo culture)
        {
            return (bool)(isChecked ?? Binding.DoNothing) // Is this the checked RadioButton? If so...
                ? OptionValue // Send 'OptionValue' back to update the associated binding. Otherwise...
                : Binding.DoNothing; // Return Binding.DoNothing, telling the binding 'ignore this change'
        }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return this;
        }
    }
}