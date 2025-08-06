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

namespace SoficoGestionDesEngagements.Controllers
{

    public class HomeController
    {

        private readonly ILogger<HomeController> logger;
        private readonly AppOptions appOptions;
        private readonly IAdsDao AdsDao;
        private readonly IBobService BobService;
        private readonly IBobRepository BobRepository;

        private GetTonnageController getTonnageController;
        HomeView? _homeView;

        public Delivery getTonnageDelivery { get; set; }
        public HomeController(IOptions<AppOptions> appOptions, ILogger<HomeController> logger, IAdsDao adsDao, IBobService bobService, IBobRepository bobRepository, GetTonnageController getTonnageController)
        {
            this.appOptions = appOptions.Value;
            this.logger = logger;
            this.AdsDao = adsDao;
            this.BobService = bobService;
            this.BobRepository = bobRepository;
            this.getTonnageController = getTonnageController;
        }

        public void GetView(HomeView h)
        {
            this._homeView = h;
            _homeView.Title_TextBlock.Text = "The title was edited from the controller";
        }

        public void RunGetTonnage()
        {
            getTonnageDelivery = new Delivery();
            
            GetTonnageView getTonnageView = new GetTonnageView(getTonnageController, this);
            getTonnageView.ShowDialog();
        }
    }
}
