using SoficoGestionDesEngagements.GUI;
using SoficoGestionDesEngagements.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using D4L.ADS.Dao;
using D4L.Bob.Repositories;
using D4L.Bob.Services;
using Microsoft.Extensions.Options;
using SoficoGestionDesEngagements.AppSettings;
using D4L.Bob.Entities.Folder;

namespace SoficoGestionDesEngagements.Controllers
{

    public class HomeController
    {

        private readonly ILogger<HomeController> logger;
        private readonly AppOptions appOptions;
        private readonly IAdsDao AdsDao;
        private readonly IBobService BobService;
        private readonly IBobRepository BobRepository;

        private TestSearchController testSearchController;
        private SearchWindowController SearchWindowController;

        HomeView? _homeView;

        public Delivery getTonnageDelivery { get; set; }

        public HomeController(IOptions<AppOptions> appOptions, ILogger<HomeController> logger, IAdsDao adsDao, IBobService bobService, IBobRepository bobRepository, TestSearchController testSearchController, SearchWindowController searchWindowController)
        {
            this.appOptions = appOptions.Value;
            this.logger = logger;
            this.AdsDao = adsDao;
            this.BobService = bobService;
            this.BobRepository = bobRepository;
            this.testSearchController = testSearchController;
            SearchWindowController = searchWindowController;
        }


        public void GetView(HomeView h)
        {
            this._homeView = h;
            VarGlobales.listCustomers = this.BobRepository.GetEntities<Compan>(VarGlobales.Bob50Folder.Path, "AC_COMPAN", ["CID", "CNAME1", "CADDRESS1", "CZIPCODE", "CLOCALITY", "CTELNO", "CBANKNO"], "CCUSTYPE = 'C'", "CID").ToList();
            VarGlobales.listSuppliers = this.BobRepository.GetEntities<Compan>(VarGlobales.Bob50Folder.Path, "AC_COMPAN", ["CID", "CNAME1", "CADDRESS1", "CZIPCODE", "CLOCALITY", "CTELNO", "CBANKNO"], "CSUPTYPE = 'S'", "CID").ToList();
        }


        public void RunTestSearch()
        {           
            TestSearchView testSearchView  = new TestSearchView(testSearchController, SearchWindowController);
            testSearchView.ShowDialog();
        }
    }
}
