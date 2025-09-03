using SoficoGestionDesEngagements.AppSettings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace SoficoGestionDesEngagements.Controllers
{
    internal class ControllerPrincipal
    {

        private readonly IHomeController _homeController;

        public ControllerPrincipal(IHomeController homeController)
        {

            _homeController = homeController;
        }

        public async Task Run()
        {
            _homeController.Run();
        }
    }
}

   