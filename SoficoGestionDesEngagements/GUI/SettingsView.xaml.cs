using SoficoGestionDesEngagements.Controllers;
using SoficoGestionDesEngagements.Models;
using MaterialDesignThemes.Wpf;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using static MaterialDesignThemes.Wpf.Theme;

namespace SoficoGestionDesEngagements.GUI
{
    /// <summary>
    /// Interaction logic for ConfigurationsView.xaml
    /// </summary>
    public partial class SettingsView : UserControl
    {
        private readonly ILogger<SettingsView> _log;
        private SettingsController _settingsController;
        private List<KeyValue_D4L> _keyValuePairs;
        List<KeyValue_D4L> _originalKeyValuePairs;
        public readonly IServiceProvider _serviceProvider;


        public SettingsView(ILogger<SettingsView> log, SettingsController settingsController, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            DataContext = this;
            _log = log;
            _settingsController = settingsController;
            _serviceProvider = serviceProvider;
            _originalKeyValuePairs = settingsController.GetKeyValueList();
            _keyValuePairs = DeepCopy(_originalKeyValuePairs);      
            dataGrid.ItemsSource = _keyValuePairs;

        }
     
        private void RefreshGUI()
        {
            _keyValuePairs = DeepCopy(_originalKeyValuePairs);
            dataGrid.ItemsSource = null;
            dataGrid.ItemsSource = _keyValuePairs;
        }

        private List<KeyValue_D4L> DeepCopy(List<KeyValue_D4L> originalList)
        {
            var newList = new List<KeyValue_D4L>();
            foreach (var item in originalList)
            {
                newList.Add(new KeyValue_D4L { Key = item.Key, Value = item.Value });
            }
            return newList;
        }            

        private void Edit_Click(object sender, RoutedEventArgs e)
        {

            var editSettingsView = new EditSettingsView(_settingsController, DeepCopy(_originalKeyValuePairs), this) ;
            editSettingsView.ShowDialog();
           
        }

        internal void UpdateSettings(List<KeyValue_D4L> modifiedData)
        {
            _originalKeyValuePairs = DeepCopy(modifiedData);
            RefreshGUI();
        }
    }
}
