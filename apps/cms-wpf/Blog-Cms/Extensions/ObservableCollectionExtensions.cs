namespace BlogCms.Extensions
{
    using System.Collections.Specialized;

    public static class ObservableCollectionExtensions
    {
        extension(INotifyCollectionChanged collection)
        {
            public void RegisterCollectionChanged(NotifyCollectionChangedEventHandler handler)
            {
                collection.CollectionChanged += handler;
            }

            public void UnregisterCollectionChanged(NotifyCollectionChangedEventHandler handler)
            {
                collection.CollectionChanged -= handler;
            }
        }
    }
}