namespace BlogCms.Bindings
{
    using System.Windows.Data;
    using Converters;

    public class RadioButtonBinding : Binding
    {
        public RadioButtonBinding(string path, object optionValue)
            : base(path)
        {
            Converter = new RadioButtonValueConverter(optionValue);
        }
    }
}