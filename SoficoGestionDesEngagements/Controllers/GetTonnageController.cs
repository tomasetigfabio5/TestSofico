using D4L.ADS.Dao;
using D4L.Bob.Repositories;
using D4L.Bob.Services;
using SoficoGestionDesEngagements.AppSettings;
using SoficoGestionDesEngagements.GUI;
using SoficoGestionDesEngagements.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Windows;
using D4L.Bob.Entities.Common;
using System.Reflection;

namespace SoficoGestionDesEngagements.Controllers
{
    public class GetTonnageController
    {
        public event EventHandler<string> ViewChangeRequest; 

        private readonly ILogger<GetTonnageController> logger;
        private readonly AppOptions appOptions;
        private readonly IAdsDao AdsDao;
        private readonly IBobService BobService;
        private readonly IBobRepository BobRepository;

        private GetTonnageView view;
        private HomeController HomeController;


        public GetTonnageController(IOptions<AppOptions> appOptions, ILogger<GetTonnageController> logger, IAdsDao adsDao, IBobService bobService, IBobRepository bobRepository)
        {
            this.appOptions = appOptions.Value;
            this.logger = logger;
            this.AdsDao = adsDao;
            this.BobService = bobService;
            this.BobRepository = bobRepository;
        }


        /// <summary>
        /// LAUNCH VIEW AND INITIALIZE THE INIT GET TONNAGE VIEW
        /// </summary>
        /// <param name="groupeView"></param>
        internal void GetView(GetTonnageView getTonnageView, HomeController homeController)
        {
            this.view = getTonnageView;
            this.HomeController = homeController;
            this.view.WindowStartupLocation = WindowStartupLocation.CenterScreen;

            view.idLiv.Text = $"{this.HomeController.getTonnageDelivery.Refbob} Order Nr. {this.HomeController.getTonnageDelivery.Numcmde}";
            view.tbSendedValue.Text = this.HomeController.getTonnageDelivery.LoadWght.ToString();

            //view.tbReceivedValue.Text = this.HomeController.getTonnageDelivery.LoadWght.ToString();
            view.tbReceivedValue.SelectedText = this.HomeController.getTonnageDelivery.LoadWght.ToString();
            view.tbReceivedValue.Focus();
        }



        /// <summary>
        /// SAVE NEW RECEIVED VALUE
        /// </summary>
        internal Boolean Save()
        {
            if (string.IsNullOrEmpty(view.tbReceivedValue.Text))
            { 
                return false; 
            }
            else
            {
                if (Convert.ToDouble(view.tbReceivedValue.Text) <= 0)
                {
                    MessageBox.Show("Invalid value", "Dev4Log", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
            }

            this.HomeController.getTonnageDelivery.LoadWght = Convert.ToDouble(view.tbReceivedValue.Text);
            return true;
        }
    }
}
