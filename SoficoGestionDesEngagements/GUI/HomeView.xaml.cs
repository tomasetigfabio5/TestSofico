using Microsoft.AspNetCore.Mvc.ModelBinding;
using SoficoGestionDesEngagements.Controllers;
using System.Windows;
using System.Windows.Controls;

namespace SoficoGestionDesEngagements.GUI
{
    /// <summary>
    /// Logique d'interaction pour user.xaml
    /// </summary>
    public partial class HomeView : UserControl
    {
        private HomeController _homeController;

        public HomeView(HomeController homeController)
        {
            InitializeComponent();
            _homeController = homeController;
            _homeController.GetView(this);
         
        }


        private void buttonEngagements_Click(object sender, RoutedEventArgs e)
        {
            
        }


        private void buttonFacturesEngagements_Click(object sender, RoutedEventArgs e)
        {

        }


        private void buttonDispatchingResponsable_Click(object sender, RoutedEventArgs e)
        {

        }


        private void buttonValidationGestionnaire_Click(object sender, RoutedEventArgs e)
        {

        }


        private void buttonValidationComptable_Click(object sender, RoutedEventArgs e)
        {

        }

        private void buttonTest_Click(object sender, RoutedEventArgs e)
        {
            _homeController.RunTestSearch();
        }
    }
}
