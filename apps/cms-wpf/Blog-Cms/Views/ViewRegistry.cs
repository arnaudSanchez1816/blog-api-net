namespace BlogCms.Views
{
    using System.Reflection;
    using System.Windows;

    public static class ViewRegistry
    {
        public static void RegisterViews(ResourceDictionary resources, Assembly assembly)
        {
            IEnumerable<Type> viewTypes = assembly.GetTypes()
                .Where(t => t.IsAbstract == false && typeof(FrameworkElement).IsAssignableFrom(t));
            foreach (Type viewType in viewTypes)
            {
                Type? viewInterface = viewType.GetInterfaces()
                    .FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IView<>));
                if (viewInterface == null)
                {
                    continue;
                }

                Type viewModelType = viewInterface.GetGenericArguments()[0];
                DataTemplate template = new DataTemplate(viewModelType)
                {
                    VisualTree = new FrameworkElementFactory(viewType)
                };
                template.Seal();

                resources.Add(new DataTemplateKey(viewModelType), template);
            }
        }
    }
}