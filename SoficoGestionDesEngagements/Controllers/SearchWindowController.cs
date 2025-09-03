using D4L.ADS.Dao;
using D4L.Bob.Entities.Folder;
using D4L.Bob.Repositories;
using D4L.Bob.Services;
using FluentFTP.Helpers;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SoficoGestionDesEngagements.AppSettings;
using SoficoGestionDesEngagements.GUI;
using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using static MaterialDesignThemes.Wpf.Theme;

namespace SoficoGestionDesEngagements.Controllers
{
    public class SearchWindowController
    {
        private readonly ILogger<SearchWindowController> logger;
        private readonly AppOptions appOptions;
        private readonly IAdsDao AdsDao;
        private readonly IBobService BobService;
        private readonly IBobRepository BobRepository;

        private SearchWindowView view;

        private List<object> originalData;
        private List<Models.ColumnDefinition> columnDefinitions = new List<Models.ColumnDefinition>();

        public SearchWindowController(IOptions<AppOptions> appOptions, ILogger<SearchWindowController> logger, IAdsDao adsDao, IBobService bobService, IBobRepository bobRepository)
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
        internal void GetView(SearchWindowView searchWindowView, string searchType, System.Windows.Controls.TextBox searchTextBox)
        {
            Int32 startRow = -1;

            this.view = searchWindowView;
            this.view.Width = 1000;
            this.view.Height = 500;

            System.Windows.Point buttonPosition = searchTextBox.PointToScreen(new System.Windows.Point(0, 0));
            var screenWidth = SystemParameters.PrimaryScreenWidth;
            var screenHeight = SystemParameters.PrimaryScreenHeight;
            double left = buttonPosition.X;
            double top = buttonPosition.Y + searchTextBox.ActualHeight + 5; 

            if (left + this.view.Width > screenWidth)
                left = screenWidth - this.view.Width - 10;
            if (top + this.view.Height > screenHeight)
                top = buttonPosition.Y - this.view.Height - 10; 

            this.view.Left = Math.Max(0, left);
            this.view.Top = Math.Max(0, top);

            VarGlobales.searchResult = null;

            columnDefinitions.Clear();
            switch (searchType)
            {
                case "CUSTOMER":
                    columnDefinitions.Add(new Models.ColumnDefinition("Cid", "Référence", 130));
                    columnDefinitions.Add(new Models.ColumnDefinition("Cname1", "Nom", 200));
                    columnDefinitions.Add(new Models.ColumnDefinition("Caddress1", "Adresse", 200));
                    columnDefinitions.Add(new Models.ColumnDefinition("Czipcode", "Code Postal", 100));
                    columnDefinitions.Add(new Models.ColumnDefinition("Clocality", "Localité", 150));
                    columnDefinitions.Add(new Models.ColumnDefinition("Cvatno", "TVA", 150));
                    columnDefinitions.Add(new Models.ColumnDefinition("Ctelno", "Tél.", 150));
                    columnDefinitions.Add(new Models.ColumnDefinition("Cbankno", "Banque", 150));
                    this.view.DataGrid.ItemsSource = VarGlobales.listCustomers;

                    startRow = VarGlobales.listCustomers.FindIndex(t => t.Cid.StartsWith(searchTextBox.Text));
                    break;
                case "SUPPLIER":
                    columnDefinitions.Add(new Models.ColumnDefinition("Cid", "Référence", 130));
                    columnDefinitions.Add(new Models.ColumnDefinition("Cname1", "Nom", 200));
                    columnDefinitions.Add(new Models.ColumnDefinition("Caddress1", "Adresse", 200));
                    columnDefinitions.Add(new Models.ColumnDefinition("Czipcode", "Code Postal", 100));
                    columnDefinitions.Add(new Models.ColumnDefinition("Clocality", "Localité", 150));
                    columnDefinitions.Add(new Models.ColumnDefinition("Cvatno", "TVA", 150));
                    columnDefinitions.Add(new Models.ColumnDefinition("Ctelno", "Tél.", 150));
                    columnDefinitions.Add(new Models.ColumnDefinition("Cbankno", "Banque", 150));
                    this.view.DataGrid.ItemsSource = VarGlobales.listSuppliers;

                    startRow = VarGlobales.listSuppliers.FindIndex(t => t.Cid.StartsWith(searchTextBox.Text));
                    break;
            }

            if (startRow > -1)
            {
                this.view.DataGrid.SelectedIndex = startRow;
                this.view.DataGrid.ScrollIntoView(this.view.DataGrid.SelectedItem);
                this.view.SearchBox.Text = searchTextBox.Text;
                this.view.SearchBox.Focus();
            }

            System.Windows.Style colTitleheaderStyle = new System.Windows.Style(typeof(DataGridColumnHeader));
            colTitleheaderStyle.Setters.Add(new Setter(DataGridColumnHeader.FontSizeProperty, 12.0));
            colTitleheaderStyle.Setters.Add(new Setter(DataGridColumnHeader.FontWeightProperty, FontWeights.Bold));
            colTitleheaderStyle.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.White));
            colTitleheaderStyle.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, Brushes.SlateGray));
            colTitleheaderStyle.Setters.Add(new Setter(DataGridColumnHeader.HorizontalContentAlignmentProperty, HorizontalAlignment.Center));
            foreach (var colDef in columnDefinitions)
            {
                var column = new DataGridTextColumn
                {
                    Header = colDef.Title,
                    Binding = new System.Windows.Data.Binding(colDef.PropertyName),
                    Width = colDef.Width > 0 ? colDef.Width : DataGridLength.Auto,                   
                    HeaderStyle = colTitleheaderStyle
                };
                if (this.view.DataGrid.Columns.Count == 0)
                {
                    column.SortDirection = ListSortDirection.Ascending;
                }

                this.view.DataGrid.Columns.Add(column);
            }
        }



        public static class DataGridHelper
        {
            public static readonly DependencyProperty IsDefaultSortColumnProperty =
                DependencyProperty.RegisterAttached("IsDefaultSortColumn",
                    typeof(bool),
                    typeof(DataGridHelper),
                    new PropertyMetadata(false, OnIsDefaultSortColumnChanged));

            public static bool GetIsDefaultSortColumn(DependencyObject obj)
            {
                return (bool)obj.GetValue(IsDefaultSortColumnProperty);
            }

            public static void SetIsDefaultSortColumn(DependencyObject obj, bool value)
            {
                obj.SetValue(IsDefaultSortColumnProperty, value);
            }

            private static void OnIsDefaultSortColumnChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            {
                if (d is DataGridColumn column && (bool)e.NewValue)
                {
                    column.SortDirection = ListSortDirection.Ascending;
                }
            }
        }


        public void DataGridSelectItem()
        {
            if (this.view.DataGrid.SelectedItem != null)
            {
                VarGlobales.searchResult = this.view.DataGrid.SelectedItem;
            }
        }


        public void DataGrid_SelectionChanged(bool fromDataGrid = false)
        {
            try
            {
                this.view.SearchBox.Text = ((Compan)this.view.DataGrid.SelectedItem).Cid;
                if (fromDataGrid)
                    this.view.DataGrid.Focus();
            }
            catch (Exception)
            {
                this.view.SearchBox.Text = "";
            }
        }


        public void SearchData(string searchValue)
        {
            Int32 oldSelectedIndex = this.view.DataGrid.SelectedIndex;
            string oldSearchValue = searchValue;

            Int32 newSelectedIndex = VarGlobales.listCustomers.FindIndex(t => t.Cid.StartsWith(searchValue));
            if (newSelectedIndex > -1)
            {
                this.view.DataGrid.SelectedIndex = newSelectedIndex;
                this.view.DataGrid.ScrollIntoView(this.view.DataGrid.SelectedItem);

                if (oldSelectedIndex == newSelectedIndex)
                {
                    this.DataGrid_SelectionChanged(false);
                }

                this.view.SearchBox.Focus();
                this.view.SearchBox.Select(oldSearchValue.Length, this.view.SearchBox.Text.Length - oldSearchValue.Length);
            }
        }



    }
}
