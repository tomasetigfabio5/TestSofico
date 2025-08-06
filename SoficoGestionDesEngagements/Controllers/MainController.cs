using SoficoGestionDesEngagements.GUI;
using SoficoGestionDesEngagements.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Drawing;
using System.Reflection;
using System.Windows;


namespace SoficoGestionDesEngagements.Controllers
{
    public class MainController
    {
        private readonly ILogger<MainController> _log;
        private readonly IServiceProvider _serviceProvider;
        private LicenseValidator _licenseValidator;

        MainWindow _mainWindow;

        public MainController(ILogger<MainController> log, IServiceProvider serviceProvider, LicenseValidator licenseValidator)
        {
            _log = log;
            _serviceProvider = serviceProvider;
            this._licenseValidator = licenseValidator;
        }

        public void ConfigureBasedOnLicenceStatus()
        {

            string licenseStatus = _licenseValidator.Status;

            if (licenseStatus.StartsWith("Valid"))
            {
                _mainWindow.contentControl.Content = _serviceProvider.GetService<HomeView>();
                _mainWindow.button_Home.Tag = "Active";
            }
            else
            {
                _mainWindow.contentControl.Content = _serviceProvider.GetService<LicenseView>();
                _mainWindow.button_Licenses.Tag = "Active";
                _mainWindow.button_Home.IsEnabled = false;
            }

        }
        internal void SetView(MainWindow mainWindow)
        {
            _mainWindow = mainWindow;
        }
        internal void Init(MainWindow mainWindow)
        {
            var version = Assembly.GetExecutingAssembly().GetName().Version;
            SetView(mainWindow);
            ConfigureBasedOnLicenceStatus();
            _mainWindow.Title = "Gestion des engagements" + version;
        }
        internal void Exit()
        {
            Application.Current.Shutdown();
        }
        public void DisplayWindow(string windowName)
        {
            _mainWindow.button_Home.Tag = "Inactive";
            _mainWindow.button_Licenses.Tag = "Inactive";
            _mainWindow.button_Logs.Tag = "Inactive";
            _mainWindow.button_Settings.Tag = "Inactive";
            _mainWindow.button_Bug.Tag = "Inactive";


            switch (windowName)
            {
                case "Home":
                    _mainWindow.contentControl.Content = _serviceProvider.GetService<HomeView>();
                    _mainWindow.button_Home.Tag = "Active";
                    break;
                case "License":
                    _mainWindow.contentControl.Content = _serviceProvider.GetService<LicenseView>();
                    _mainWindow.button_Licenses.Tag = "Active";
                    break;
                case "Logs":
                    _mainWindow.contentControl.Content = _serviceProvider.GetService<LogsView>();
                    _mainWindow.button_Logs.Tag = "Active";
                    break;
                case "Configs":
                    _mainWindow.contentControl.Content = _serviceProvider.GetService<SettingsView>();
                    _mainWindow.button_Settings.Tag = "Active";
                    break;
                case "Bug":
                    _mainWindow.contentControl.Content = _serviceProvider.GetService<BugView>();
                    _mainWindow.button_Bug.Tag = "Active";
                    break;
                default:
                    _log.LogError("Unknown window: {WindowName}", windowName);
                    break;
            }
        }

    }


}
