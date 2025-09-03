using D4L.ADS.Dao;
using D4L.Bob.Repositories;
using D4L.Bob.Services;
using D4L.Encryption.Aes.Services.Aes;
using D4L.Extensions;
using D4L.License.Services.License;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Events;
using SoficoGestionDesEngagements.AppSettings;
using SoficoGestionDesEngagements.Controllers;
using SoficoGestionDesEngagements.GUI;
using SoficoGestionDesEngagements.Models;
using SoficoGestionDesEngagements.Validators.AppSettings;
using System;
using System.Diagnostics;
using System.Linq;
using System.Windows;

namespace SoficoGestionDesEngagements
{
    public static class Program
    {
        public static IHost? host { get; private set; }

        [STAThread]
        static void Main(string[] args)
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
                .Enrich.FromLogContext()
                .WriteTo.Conditional(
                    e => e.Level == LogEventLevel.Error || e.Level == LogEventLevel.Fatal,
                    writeTo => writeTo.File(
                        "Logs/Errors-.txt",
                        rollingInterval: RollingInterval.Day,
                        outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}"
                    )
                )
                .WriteTo.Conditional(
                    e => e.Level == LogEventLevel.Information,
                    writeTo => writeTo.File(
                        "Logs/Information-.txt",
                        rollingInterval: RollingInterval.Day,
                        outputTemplate: "[{Timestamp:HH:mm:ss}] {Message:lj}{NewLine}{Exception}"
                    )
                )
                .CreateLogger(); 

            try
            {
                IHost host = Host.CreateDefaultBuilder(args)
                    .ConfigureAppConfiguration((context, configBuilder) =>
                    {
                        configBuilder.SetBasePath(AppContext.BaseDirectory)
                            .AddJsonFile("appsettings.json", false, true)
                            .AddJsonFile($"appsettings.{context.HostingEnvironment.EnvironmentName}.json", true, true)
                            .Build();
                    })
                    .ConfigureServices((hostContext, services) =>
                    {
                        services.AddWithFluentValidationValidation<AppOptions, AppOptionsValidator>("App");

                        // AJOUT DES CONTROLLERS EN DI
                        services.AddSingleton<MainWindow>(provider =>
                            new MainWindow(provider.GetRequiredService<MainController>()));
                        services.AddScoped<MainController>();
                        services.AddScoped<ConnectController>();
                        services.AddScoped<HomeController>();
                        services.AddScoped<SettingsController>();
                        services.AddScoped<LogController>();
                        services.AddScoped<LicenseController>();
                        services.AddScoped<CryptController>();
                        services.AddSingleton<LicenseValidator>();
                        services.AddSingleton<Controllers.GetTonnageController>();
                        services.AddSingleton<Controllers.SearchWindowController>();
                        services.AddSingleton<Controllers.TestSearchController>();
                        services.AddScoped<IBobService, BobService>();
                        services.AddScoped<IBobRepository, BobRepository>();
                        services.AddScoped<IAdsDao, AdsDao>();

                        // AJOUT DES VIEWS EN DI
                        services.AddScoped<ConnectView>();
                        services.AddScoped<HomeView>();
                        services.AddScoped<LogsView>();
                        services.AddScoped<ExportLogFilesView>();
                        services.AddScoped<SettingsView>();
                        services.AddScoped<LicenseView>();
                        services.AddScoped<CryptUtilityView>();
                        services.AddScoped<BugView>();
                        services.AddScoped<GetTonnageView>();
                        services.AddScoped<SearchWindowView>();
                        services.AddScoped<TestSearchView>();
                        services.AddScoped<ILicenseService, LicenseService>();
                        services.AddScoped<IAesService, AesService>();

                        services.AddSerilog();
                    })
                    .Build();

                // RUN ONLY ONE PROCESS
                Process current = Process.GetCurrentProcess();
                Process[] processes = Process.GetProcessesByName(current.ProcessName);
                if (processes.Count(p => p.ProcessName == current.ProcessName) <= 1)
                    RunApp(host);
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Application could not start.");
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        private static void RunApp(IHost host)
        {
            var app = new Application();

            using var scope = host.Services.CreateScope();
            var mainWindows = scope.ServiceProvider.GetRequiredService<MainWindow>();

            app.Run(mainWindows);
        }
    }
}
