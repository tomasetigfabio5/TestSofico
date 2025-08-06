using SoficoGestionDesEngagements.Controllers;
using SoficoGestionDesEngagements.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace SoficoGestionDesEngagements.GUI
{
    public partial class ExportLogFilesView : Window
    {
        private readonly ILogger<ExportLogFilesView> _log;
        private List<LogFile> _allLogFiles;
        private ObservableCollection<LogFile> _displayedLogFiles;
        private LogController _logController;

        public ExportLogFilesView(ILogger<ExportLogFilesView> log, LogController logController)
        {
            InitializeComponent();
            _log = log;
            _logController = logController;
            _allLogFiles = _logController.GetLogFilesWithPrefix("all");
            _displayedLogFiles = new ObservableCollection<LogFile>(_allLogFiles);
            filesList.ItemsSource = _displayedLogFiles;
            logTypeComboBox.SelectedItem = logTypeComboBox.Items[0];
        }
        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = true;     
            this.Hide();         
        }

        private void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            var saveFileDialog = new SaveFileDialog
            {
                Filter = "ZIP Files (*.zip)|*.zip",
                DefaultExt = "zip",
                Title = "Export log files",
                OverwritePrompt = true,
            };

            if (saveFileDialog.ShowDialog() != true)
            {
                return; // If canceled /!\
            }

            var zipFilePath = saveFileDialog.FileName;

            try
            {
                if (File.Exists(zipFilePath))
                {
                    File.Delete(zipFilePath);
                }

                var selectedFiles = _displayedLogFiles.Where(logFile => logFile.IsSelected).ToList();

                if (selectedFiles.Count == 0)
                {
                    MessageBox.Show("No files selected for export.");
                    return;
                }
                _logController.ExportSelectedFiles(selectedFiles, zipFilePath);

                MessageBox.Show("Log files exported successfully.");
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Error exporting logs: {ErrorMessage}", ex.Message);
                MessageBox.Show("Failed to export logs. Please try again.");
            }
        }

        private void FilterLogFiles(object sender, SelectionChangedEventArgs e)
        {
            ComboBox comboBox = sender as ComboBox;
            ComboBoxItem selectedItem = comboBox.SelectedItem as ComboBoxItem;

            if (selectedItem != null)
            {
                string logType = selectedItem.Content.ToString();
                _displayedLogFiles.Clear();

                IEnumerable<LogFile> filteredLogs = null;

                if (logType.Equals("All", StringComparison.OrdinalIgnoreCase))
                {
                    filteredLogs = _allLogFiles;
                }
                else if (logType.Equals("Other", StringComparison.OrdinalIgnoreCase))
                {
                    filteredLogs = _allLogFiles.Where(logFile =>
                        !logFile.Name.StartsWith("Information", StringComparison.OrdinalIgnoreCase) &&
                        !logFile.Name.StartsWith("Error", StringComparison.OrdinalIgnoreCase) &&
                        !logFile.Name.StartsWith("Warning", StringComparison.OrdinalIgnoreCase));
                }
                else
                {
                    filteredLogs = _allLogFiles.Where(logFile =>
                        logFile.Name.StartsWith(logType, StringComparison.OrdinalIgnoreCase));
                }

                foreach (var logFile in filteredLogs)
                {
                    _displayedLogFiles.Add(logFile);
                }

                // Deselect checkboxes when the combobox selection changes
                DeselectAll();
            }
        }

        #region Checkbox Filters Management

        private List<CheckBox> GetAllFilterCheckBoxes()
        {
            return new List<CheckBox> { cbAll, cbToday, cbCurrentMonth, cbLast7Days, cbLast14Days };
        }

        private void OnFilterCheckBoxChanged(object sender, RoutedEventArgs e)
        {
            if (sender is not CheckBox changedCheckBox) return;

            var allCheckBoxes = GetAllFilterCheckBoxes();

            bool isChecked = changedCheckBox.IsChecked ?? false;

            if (isChecked == true)
            {
                DeselectOtherCheckBoxes(allCheckBoxes, changedCheckBox);
                ApplyDateFilter(changedCheckBox);
            }
            else
            {
                if (NoCheckBoxIsChecked(allCheckBoxes))
                {
                    DeselectAll();
                }
            }
        }

        private static bool NoCheckBoxIsChecked(List<CheckBox> allCheckBoxes)
        {
            return allCheckBoxes.All(cb => cb.IsChecked == false);
        }

        private void DeselectAll()
        {
            foreach (var logFile in _displayedLogFiles)
            {
                logFile.IsSelected = false;
            }
            filesList.Items.Refresh();
        }

        private static void DeselectOtherCheckBoxes(List<CheckBox> allCheckBoxes, CheckBox excludeCheckBox)
        {
            foreach (var cb in allCheckBoxes)
            {
                if (cb != excludeCheckBox)
                {
                    cb.IsChecked = false;
                }
            }
        }

        private void ApplyDateFilter(CheckBox filterCheckBox)
        {
            DateTime? dateThreshold = null;

            switch (filterCheckBox)
            {
                case var cb when cb == cbToday:
                    dateThreshold = DateTime.Now.Date;
                    break;

                case var cb when cb == cbLast7Days:
                    dateThreshold = DateTime.Now.Date.AddDays(-7);
                    break;

                case var cb when cb == cbLast14Days:
                    dateThreshold = DateTime.Now.Date.AddDays(-14);
                    break;

                case var cb when cb == cbCurrentMonth:
                    dateThreshold = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    break;
                case var cb when cb == cbAll:
                    dateThreshold = DateTime.Now.AddYears(-50);
                    break;

                default:
                    dateThreshold = null;
                    break;
            }

            if (dateThreshold.HasValue)
            {
                foreach (var logFile in _displayedLogFiles)
                {
                    logFile.IsSelected = logFile.LastModified.Date >= dateThreshold.Value;
                }
                filesList.Items.Refresh();
            }
        }

        #endregion
    }
}

