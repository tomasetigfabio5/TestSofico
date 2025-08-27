using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using SoficoGestionDesEngagements.Controllers;
using SoficoGestionDesEngagements.Models;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;


namespace SoficoGestionDesEngagements.GUI
{
    /// <summary>
    /// Logique d'interaction pour user.xaml
    /// </summary>
    public partial class ConnectView : UserControl
    {
        private ConnectController connectController;

        public ConnectView(ConnectController _connectController)
        {
            InitializeComponent();
            connectController = _connectController;
            connectController.GetView(this);
            DataContext = this;
        }


        private void buttonConnect_Click(object sender, RoutedEventArgs e)
        {
            connectController.ConnectClick();
        }
    }


}

