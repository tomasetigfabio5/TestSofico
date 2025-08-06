using SoficoGestionDesEngagements.Controllers;
using SoficoGestionDesEngagements.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace SoficoGestionDesEngagements.GUI
{
    public partial class LogsView : UserControl
    {
        private readonly LogController _logController;
        private List<LogEntry> _allLogEntries;
        private ObservableCollection<LogEntry> _displayedLogEntries;
        private string _selectedLogType = "All";
        ExportLogFilesView _exportLogFilesView;
        public LogEntry SelectedLog { get; set; }

        public LogsView(LogController logController, ExportLogFilesView exportLogFilesView)
        {
            _logController = logController;
            InitializeComponent();
            _displayedLogEntries = new ObservableCollection<LogEntry>();
            LoadAllLogs();
            logTypeComboBox.SelectedItem = logTypeComboBox.Items[0];
            _exportLogFilesView = exportLogFilesView;
        }

        private void LoadAllLogs()
        {
            _allLogEntries = _logController.GetLogEntriesWithPrefix("all");
            FilterLogs(_selectedLogType); // Appliquer le filtre save
            logListView.ItemsSource = _displayedLogEntries;
        }

        private void FilterLogs(string logType)
        {
            _displayedLogEntries.Clear(); 

            if (logType.Equals("All", StringComparison.OrdinalIgnoreCase))
            {
                foreach (var logEntry in _allLogEntries)
                {
                    _displayedLogEntries.Add(logEntry);
                }
            }
            else if (logType.Equals("Other", StringComparison.OrdinalIgnoreCase))
            {
                foreach (var logEntry in _allLogEntries.Where(entry => !entry.LogLevel.StartsWith("Information", StringComparison.OrdinalIgnoreCase) &&
                                                                        !entry.LogLevel.StartsWith("Error", StringComparison.OrdinalIgnoreCase) &&
                                                                        !entry.LogLevel.StartsWith("Warning", StringComparison.OrdinalIgnoreCase)))
                {
                    _displayedLogEntries.Add(logEntry);
                }
            }
            else
            {
                foreach (var logEntry in _allLogEntries.Where(entry => entry.LogLevel.StartsWith(logType, StringComparison.OrdinalIgnoreCase)))
                {
                    _displayedLogEntries.Add(logEntry);
                }
            }
        }


        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadAllLogs(); 
            logDetails.Text = "";
            selectedFileName.Text = "";
            selectedFileName.Visibility = Visibility.Collapsed;
        }

        private void LogListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.AddedItems.Count > 0)
            {
                SelectedLog = e.AddedItems[0] as LogEntry;
                logDetails.Text = SelectedLog?.FullMessage ?? "No details available";
                ScrollViewer.ScrollToEnd();

                selectedFileName.Text = $"{SelectedLog?.Timestamp.ToString("dd MMMM yyyy")} - {SelectedLog?.LogLevel}";
                selectedFileName.Visibility = Visibility.Visible;
            }
        }

        private void LogTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (logTypeComboBox.SelectedItem != null)
            {
                var comboBoxItem = (ComboBoxItem)logTypeComboBox.SelectedItem;
                var selectedLogType = comboBoxItem.Content.ToString();

                if (!string.IsNullOrEmpty(selectedLogType))
                {
                    _selectedLogType = selectedLogType; // save le filtre
                    FilterLogs(selectedLogType);
                }

                if (logDetails != null)
                {
                    logDetails.Text = "";
                    selectedFileName.Text = "";
                    selectedFileName.Visibility = Visibility.Collapsed;
                }
            }
        }


        private void ExportLogsButton_Click(object sender, RoutedEventArgs e)
        {
           
            _exportLogFilesView.ShowDialog();
        }
    }
}
