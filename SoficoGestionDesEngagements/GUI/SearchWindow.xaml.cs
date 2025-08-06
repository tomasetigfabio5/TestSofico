using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace SoficoGestionDesEngagements.GUI
{
    public partial class SearchWindow : Window
    {
        private List<object> originalData;
        private List<ColumnDefinition> columnDefinitions;

        public SearchWindow(List<object> data, List<ColumnDefinition> columns)
        {
            InitializeComponent();
            originalData = data;
            columnDefinitions = columns;
            SetupDataGrid();
            SearchBox.TextChanged += SearchBox_TextChanged;
        }

        private void SetupDataGrid()
        {
            DataGrid.Columns.Clear();
            foreach (var colDef in columnDefinitions)
            {
                var column = new DataGridTextColumn
                {
                    Header = colDef.Title,
                    Binding = new System.Windows.Data.Binding(colDef.PropertyName),
                    Width = colDef.Width > 0 ? colDef.Width : DataGridLength.Auto
                };
                DataGrid.Columns.Add(column);
            }
            DataGrid.ItemsSource = originalData;
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string query = SearchBox.Text.ToLower();
            var filtered = originalData.Where(item =>
                columnDefinitions.Any(col =>
                {
                    var prop = item.GetType().GetProperty(col.PropertyName);
                    if (prop != null)
                    {
                        var value = prop.GetValue(item)?.ToString()?.ToLower();
                        return value != null && value.Contains(query);
                    }
                    return false;
                })).ToList();

            DataGrid.ItemsSource = filtered;
        }
    }

    public class ColumnDefinition
    {
        public string PropertyName { get; set; }
        public string Title { get; set; }
        public double Width { get; set; }

        public ColumnDefinition(string propertyName, string title, double width)
        {
            PropertyName = propertyName;
            Title = title;
            Width = width;
        }
    }
}


