using ApplicationBusiness;
using ApplicationBusiness.Interfaces;
using Data;
using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Repository;

namespace WindowsFormsCleanArchitecture
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            var services = new ServiceCollection();
            ConfigureServices(services);

            using var serviceProvider = services.BuildServiceProvider();
            using var scope = serviceProvider.CreateScope();

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            //ApplicationConfiguration.Initialize();
            //Application.Run(new FormMain());

            var mainForm = scope.ServiceProvider.GetRequiredService<FormMain>();
            Application.Run(mainForm);
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            var configuration = new ConfigurationBuilder()
                                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                                    .Build();

            var connectionString =
                Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
                ?? configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "Connection string 'DefaultConnection' is not configured.");

            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(connectionString));

            services.AddTransient<AddBrand>();
            services.AddTransient<EditBrand>();
            services.AddTransient<IBrandRepository, BrandRepository>();
            services.AddTransient<IRepository<Brand>, BrandRepository>();

            services.AddTransient<AddBeer>();
            services.AddTransient<EditBeer>();
            services.AddTransient<IBeerRepository, BeerRepository>();
            services.AddTransient<IRepository<Beer>, BeerRepository>();

            services.AddTransient<FormMain>();
            services.AddTransient<FormBrand>();
            services.AddTransient<FormNewEditBrand>();
            services.AddTransient<FormBeer>();
            services.AddTransient<FormNewEditBeer>();
        }
    }
}