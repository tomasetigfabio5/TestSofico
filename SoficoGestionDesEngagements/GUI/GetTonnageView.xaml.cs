using SoficoGestionDesEngagements.Controllers;
using SoficoGestionDesEngagements.Models;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SoficoGestionDesEngagements.GUI
{
    public partial class GetTonnageView : Window
    {
        private GetTonnageController GetTonnageController;
        private HomeController HomeController;


        public GetTonnageView(GetTonnageController _getTonnageController, HomeController homeController)
        {
            InitializeComponent();

            GetTonnageController = _getTonnageController;
            HomeController= homeController;
            this.GetTonnageController.GetView(this, homeController);
        }


        private void OnButtonSaveClick(object sender, RoutedEventArgs e)
        {
            if (GetTonnageController.Save())
                this.Close();               
        }


        private void DecimalTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            D4L_XamlTools.DecimalTextBox_KeyDown(sender, e);
        }


        private void DecimalTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            D4L_XamlTools.DecimalTextBox_PreviewTextInput(sender, e);
        }
    }
}
