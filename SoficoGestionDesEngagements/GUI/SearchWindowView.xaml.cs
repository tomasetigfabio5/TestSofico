using MailKit.Search;
using SoficoGestionDesEngagements.Controllers;
using SoficoGestionDesEngagements.Models;
using System.Collections.Generic;
using System.ComponentModel;
using System.DirectoryServices;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace SoficoGestionDesEngagements.GUI
{
    public partial class SearchWindowView : Window
    {
        private List<object> originalData;
        private List<Models.ColumnDefinition> columnDefinitions;
        private SearchWindowController searchWindowController;

        public SearchWindowView(SearchWindowController _searchWindowController, string searchType, TextBox searchTextBox)
        {
            InitializeComponent();
            searchWindowController = _searchWindowController;
            this.searchWindowController.GetView(this, searchType, searchTextBox);
        }


        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            this.searchWindowController.SearchData(this.SearchBox.Text);
        }


        private void Window_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                var focusedElement = Keyboard.FocusedElement;
                if (focusedElement != null)
                {
                    if (focusedElement.GetType().Name == "DataGridCell")
                    {
                        this.searchWindowController.DataGridSelectItem();
                        e.Handled = true;

                        this.Close();
                    }                       
                }
            }
            else
            {
                if (e.Key == System.Windows.Input.Key.Escape)
                {
                    e.Handled = true;
                    this.Close();
                }
            }
        }


        private void DataGrid_PreviewMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            this.searchWindowController.DataGridSelectItem();
            e.Handled = true;
            this.Close();
        }


        private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string originalSourceObjectName = ((System.Windows.FrameworkElement)e.OriginalSource).Name.ToString();
            
            this.searchWindowController.DataGrid_SelectionChanged(((System.Windows.FrameworkElement)e.OriginalSource).Name.ToString() == "DataGrid" ? true : false);
        }


        private void SearchBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                this.searchWindowController.DataGridSelectItem();
                e.Handled = true;
                this.Close();
            }
        }

    }
}


