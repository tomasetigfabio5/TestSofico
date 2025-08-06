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
        private GetTonnageController? _getTonnageController;

        public HomeView(HomeController homeController)
        {
            InitializeComponent();
            _homeController = homeController;
            _homeController.GetView(this);
         
        }


        private void OnButton1Click(object sender, RoutedEventArgs e)
        {
            
        }

        private void OnButton2Click(object sender, RoutedEventArgs e)
        {
            _homeController.RunGetTonnage();
        }

        private void button1_ColorChanged(object sender, RoutedPropertyChangedEventArgs<System.Windows.Media.Color> e)
        {

        }
    }
}
