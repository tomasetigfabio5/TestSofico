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

    public class ConnectController
    {

        private readonly ILogger<HomeController> logger;
        private readonly AppOptions appOptions;
        private readonly IAdsDao AdsDao;
        private readonly IBobService BobService;
        private readonly IBobRepository BobRepository;

        ConnectView? _connectView;

        public ConnectController(IOptions<AppOptions> appOptions, ILogger<HomeController> logger, IAdsDao adsDao, IBobService bobService, IBobRepository bobRepository)
        {
            this.appOptions = appOptions.Value;
            this.logger = logger;
            this.AdsDao = adsDao;
            this.BobService = bobService;
            this.BobRepository = bobRepository;
        }

        public void GetView(ConnectView h)
        {
            this._connectView = h;
        }
    }
}
