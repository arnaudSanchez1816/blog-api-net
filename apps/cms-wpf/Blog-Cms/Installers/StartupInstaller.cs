namespace BlogCms.Installers
{
    using Microsoft.Extensions.DependencyInjection;
    using Services;

    public static class StartupInstaller
    {
        public static IServiceCollection InstallStartupInitializers(this IServiceCollection services)
        {
            // Register startup initializers for each already registered singleton services via reflection
            List<ServiceDescriptor> initializers = services
                .Where(d => d.IsKeyedService == false &&
                            typeof(IStartupInitializer).IsAssignableFrom(d.ImplementationType))
                .ToList();
            foreach (ServiceDescriptor descriptor in initializers)
            {
                if (descriptor.Lifetime != ServiceLifetime.Singleton)
                {
                    throw new InvalidOperationException(
                        $"{descriptor.ImplementationType} is registered as {descriptor.Lifetime}, " +
                        $"but an {nameof(IStartupInitializer)} must be a singleton.");
                }

                services.AddSingleton<IStartupInitializer>(sp =>
                    (IStartupInitializer)sp.GetRequiredService(descriptor.ServiceType));
            }

            return services;
        }
    }
}