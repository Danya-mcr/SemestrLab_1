using Microsoft.Extensions.DependencyInjection;
using SemestrLab1_CSHARP.ApiClients;

namespace SemestrLab1_CSHARP
{
    internal static class Program
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var services = new ServiceCollection();

            services.AddSingleton<TgroupApiClient>();
            services.AddSingleton<TpropertyApiClient>();
            services.AddSingleton<TrelationApiClient>();

            services.AddTransient<Form1>();

            ServiceProvider = services.BuildServiceProvider();

            var mainForm = ServiceProvider.GetRequiredService<Form1>();

            Application.Run(mainForm);
        }

    }
}