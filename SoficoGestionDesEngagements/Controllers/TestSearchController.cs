using D4L.ADS.Dao;
using D4L.Bob.Entities.Folder;
using D4L.Bob.Entities.Common;
using D4L.Bob.Repositories;
using D4L.Bob.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NPOI.SS.Formula.Functions;
using SoficoGestionDesEngagements.AppSettings;
using SoficoGestionDesEngagements.GUI;
using SoficoGestionDesEngagements.Models;
using System.Reflection;
using System.Windows;
using MaterialDesignThemes.Wpf;
using System.Windows.Controls;

namespace SoficoGestionDesEngagements.Controllers
{
    public class TestSearchController
    {
        public event EventHandler<string> ViewChangeRequest; 

        private readonly ILogger<TestSearchController> logger;
        private readonly AppOptions appOptions;
        private readonly IAdsDao AdsDao;
        private readonly IBobService BobService;
        private readonly IBobRepository BobRepository;

        private TestSearchView view;
        private SearchWindowController searchWindowController;

        public TestSearchController(IOptions<AppOptions> appOptions, ILogger<TestSearchController> logger, IAdsDao adsDao, IBobService bobService, IBobRepository bobRepository, SearchWindowController searchWindowController)
        {
            this.appOptions = appOptions.Value;
            this.logger = logger;
            this.AdsDao = adsDao;
            this.BobService = bobService;
            this.BobRepository = bobRepository;
            this.searchWindowController = searchWindowController;
        }


        /// <summary>
        /// LAUNCH VIEW AND INITIALIZE THE INIT GET TONNAGE VIEW
        /// </summary>
        /// <param name="groupeView"></param>
        internal void GetView(TestSearchView testSearchView)
        {
            this.view = testSearchView;
            this.view.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            view.tbReceivedValue.Focus();
        }


        internal void CallSearchWindows(string searchType, TextBox searchTextBox)
        {
            SearchWindowView searchWindowView;
            searchWindowView = new SearchWindowView(searchWindowController, searchType, searchTextBox);
            searchWindowView.ShowDialog();

            if (VarGlobales.searchResult != null)
            {
                switch (searchTextBox.Name)
                {
                    case "tbReceivedValue":
                        this.view.tbReceivedValue.Text = ((Compan)VarGlobales.searchResult).Cid;
                        this.view.ScgTitle.Text = ((Compan)VarGlobales.searchResult).Cname1;
                        break;
                    case "AdjudicataireIdTextBox":
                        this.view.AdjudicataireIdTextBox.Text = ((Compan)VarGlobales.searchResult).Cid;
                        this.view.AdjudicataireNomTextBox.Text = ((Compan)VarGlobales.searchResult).Cname1;
                        break;
                    default:
                        break;
                }
            }
        }
    }
}
