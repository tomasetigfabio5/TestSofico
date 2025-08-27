using D4L.ADS.Dao;
using D4L.Bob.Repositories;
using D4L.Bob.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SoficoGestionDesEngagements.AppSettings;
using SoficoGestionDesEngagements.GUI;
using SoficoGestionDesEngagements.Models;
using System.Drawing;
using System.Reflection;
using System.Windows;


namespace SoficoGestionDesEngagements.Controllers
{
    public class MainController
    {
        private readonly AppOptions appOptions;
        private readonly ILogger<MainController> _log;
        private readonly IAdsDao AdsDao;
        private readonly IBobService BobService;
        private readonly IBobRepository BobRepository;
        private readonly IServiceProvider _serviceProvider;
        private LicenseValidator _licenseValidator;
        private ConnectController connectController;

        MainWindow _mainWindow;

        private ConnectController _connectController;

        private void InitializeHandlers()
        {
            this._connectController.ViewChangeRequest += OnViewChangeRequest;
        }

        private void OnViewChangeRequest(object sender, string viewName)
        {
            if (VarGlobales.activeUserAd != null)
            {
                _mainWindow.button_Home.IsEnabled = true;
            }               

            this.DisplayWindow(viewName);
        }

        public MainController(IOptions<AppOptions> appOptions, ILogger<MainController> log, IAdsDao adsDao, IBobService bobService, IBobRepository bobRepository, IServiceProvider serviceProvider, LicenseValidator licenseValidator, ConnectController connectController)
        {
            this.appOptions = appOptions.Value;
            this._log = log;
            this.AdsDao = adsDao;
            this.BobService = bobService;
            this.BobRepository = bobRepository;
            this._serviceProvider = serviceProvider;
            this._licenseValidator = licenseValidator;
            this._connectController = connectController;

            InitializeHandlers();
        }


        internal void SetView(MainWindow mainWindow)
        {
            mainWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            this._mainWindow = mainWindow;
        }


        internal void Init(MainWindow mainWindow)
        {
            // OUVERTURE DU DOSSIER BOB50 ET LECTURE DE LA CONFIGURATION
            VarGlobales.Bob50Folder = this.BobRepository.GetFolderWithExistingAcConfigFile(BobService.ReadBobIniFileContent(appOptions.BobDirectory).CommonDataDirectoryPath, appOptions.BobCompany);
            VarGlobales.Bob50Config = BobRepository.GetEntity<D4L.Bob.Entities.Folder.Config>(VarGlobales.Bob50Folder.Path, "AC_CONFIG");

            SetView(mainWindow);
            ConfigureBasedOnLicenceStatus();
        }

        internal void Exit()
        {
            Application.Current.Shutdown();
        }


        public void ConfigureBasedOnLicenceStatus()
        {
            string licenseStatus = _licenseValidator.Status;

            if (licenseStatus.StartsWith("Valid"))
            {
                _mainWindow.contentControl.Content = _serviceProvider.GetService<ConnectView>();
                _mainWindow.button_Connect.Tag = "Active";
                _mainWindow.button_Connect.IsEnabled = true;
                _mainWindow.button_Home.IsEnabled = false;
            }
            else
            {
                _mainWindow.contentControl.Content = _serviceProvider.GetService<LicenseView>();
                _mainWindow.button_Licenses.Tag = "Active";
                _mainWindow.button_Connect.IsEnabled = false;
                _mainWindow.button_Home.IsEnabled = false;
            }

        }



        public void DisplayWindow(string windowName)
        {
            _mainWindow.button_Connect.Tag = "Inactive";
            _mainWindow.button_Home.Tag = "Inactive";
            _mainWindow.button_Licenses.Tag = "Inactive";
            _mainWindow.button_Logs.Tag = "Inactive";
            _mainWindow.button_Settings.Tag = "Inactive";
            _mainWindow.button_Bug.Tag = "Inactive";

            switch (windowName)
            {
                case "Connect":
                    _mainWindow.contentControl.Content = _serviceProvider.GetService<ConnectView>();
                    _mainWindow.button_Connect.Tag = "Active";
                    break;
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
