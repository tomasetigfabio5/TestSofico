using SoficoGestionDesEngagements.AppSettings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace SoficoGestionDesEngagements.Controllers
{
    internal class ControllerPrincipal
    {

        private readonly MainController _mainController;

        public ControllerPrincipal(MainController mainController)
        {

            _mainController = mainController;
        }


    }
}

   