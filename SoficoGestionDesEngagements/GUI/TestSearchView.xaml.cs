using D4L.Bob.Entities.Link;
using NPOI.SS.Formula.Functions;
using SoficoGestionDesEngagements.Controllers;
using SoficoGestionDesEngagements.Models;
using System.Linq.Expressions;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SoficoGestionDesEngagements.GUI
{
    public partial class TestSearchView : Window
    {
        private TestSearchController testSearchController;
        private SearchWindowController searchWindowController;


        public TestSearchView(TestSearchController _testSearchController, SearchWindowController _searchWindowController)
        {
            InitializeComponent();

            testSearchController = _testSearchController;
            searchWindowController = _searchWindowController; 
            this.testSearchController.GetView(this);
        }


        private void buttonSearchCustomer_Click(object sender, RoutedEventArgs e)
        {
            testSearchController.CallSearchWindows("CUSTOMER", this.tbReceivedValue);
        }


        private void buttonSearchAdjudicataire_Click(object sender, RoutedEventArgs e)
        {
            testSearchController.CallSearchWindows("SUPPLIER", this.AdjudicataireIdTextBox);
        }


        private void DatePicker_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            D4L_XamlTools.DatePicker_PreviewTextInput(sender, e);
        }


        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.SystemKey == Key.Down && Keyboard.Modifiers == ModifierKeys.Alt)
            {
                string originalSourceObjectName = ((System.Windows.FrameworkElement)e.OriginalSource).Name.ToString();
                if (originalSourceObjectName == "tbReceivedValue" || originalSourceObjectName == "AdjudicataireIdTextBox")
                {
                    TextBox searchTextBox = e.OriginalSource as TextBox;
                    testSearchController.CallSearchWindows(searchTextBox.Tag.ToString(), searchTextBox);
                }
                e.Handled = true;
            }
            else
            {
                if (Key.Enter == e.Key)
                {
                    if (e.OriginalSource is UIElement element)
                    {
                        element.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
                        e.Handled = true;
                    }
                }
            }
        }
    }
}
