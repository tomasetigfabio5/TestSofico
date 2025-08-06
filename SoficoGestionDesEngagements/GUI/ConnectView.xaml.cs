using Microsoft.AspNetCore.Mvc.ModelBinding;
using SoficoGestionDesEngagements.Controllers;
using System.Windows;
using System.Windows.Controls;

namespace SoficoGestionDesEngagements.GUI
{
    /// <summary>
    /// Logique d'interaction pour user.xaml
    /// </summary>
    public partial class ConnectView : UserControl
    {
        private ConnectController _connectController;

        public ConnectView(ConnectController connectController)
        {
            InitializeComponent();
            _connectController = connectController;
            _connectController.GetView(this);
         
        }
    }
}
