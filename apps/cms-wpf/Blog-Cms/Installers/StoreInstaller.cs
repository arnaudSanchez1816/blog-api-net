namespace BlogCms.Installers
{
    using Microsoft.Extensions.DependencyInjection;
    using Stores;
    using Stores.Posts;

    public static class StoreInstaller
    {
        public static IServiceCollection InstallStores(this IServiceCollection services)
        {
            services.AddScoped<ITagStore, TagStore>();
            services.AddScoped<IPostStore, PostStore>();

            return services;
        }
    }
}