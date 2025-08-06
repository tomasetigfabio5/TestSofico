using SoficoGestionDesEngagements.Controllers;
using SoficoGestionDesEngagements.Models;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SoficoGestionDesEngagements.GUI
{
    public partial class LicenseView : UserControl
    {
        private readonly ILogger<LicenseView> _log;
        private LicenseController _licenseController;
        public List<KeyValue_D4L> KeyValueList { get; set; }
        LicenseData licenseData;


        public LicenseView(ILogger<LicenseView> log, LicenseController licenseController)
        {
            InitializeComponent();
            _log = log;
            _licenseController = licenseController;
            licenseData = _licenseController.LoadLicense();
            KeyValueList = licenseData.ToKeyValueList();
            KeyValueList.RemoveAll(kv => kv.Key == "Hash");
            LicenseDataGrid.ItemsSource = KeyValueList;
            UpdateLicenseStatusAndTimeRemaining();
        }

        private void UpdateLicenseStatusAndTimeRemaining()
        {
            try
            {
                string licenseStatus = _licenseController.GetLicStatus();
                int remainingDays = _licenseController.GetLicenseRemainingDays();

                if (licenseStatus.StartsWith("Valid"))
                {
                    LicenseDataGrid.Visibility = Visibility.Visible;
                    LicenseTimeRemainingTextBlock.Text = $"Time remaining: {remainingDays} days";
                    LicenseTimeRemainingTextBlock.Foreground = remainingDays > 7 ?
                                                               (SolidColorBrush)FindResource("CustomGreenBrush") :
                                                               (SolidColorBrush)FindResource("CustomRedBrush");
                }
                else if (licenseStatus.StartsWith("Expired"))
                {
                    LicenseDataGrid.Visibility = Visibility.Visible;
                    LicenseTimeRemainingTextBlock.Text = $"License expired {remainingDays} days ago";
                    LicenseTimeRemainingTextBlock.Foreground = (SolidColorBrush)FindResource("CustomRedBrush");
                }
                else // Invalid
                {
                    LicenseDataGrid.Visibility = Visibility.Collapsed; // Hide the data grid
                    LicenseTimeRemainingTextBlock.Text = "Invalid license";
                    LicenseTimeRemainingTextBlock.Foreground = (SolidColorBrush)FindResource("CustomRedBrush");
                }
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Error updating license status and remaining time: {ErrorMessage}", ex.Message);
            }
        }

        private void OnRenewLicenseClick(object sender, RoutedEventArgs e)
        {
            try
            {
                _licenseController.SendRenewalEmail(KeyValueList);
                _log.LogInformation("Renewal email sent successfully.");
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Error sending renewal email: {ErrorMessage}", ex.Message);
                MessageBox.Show($"Error opening mail client. Please try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OnImportLicenseClick(object sender, RoutedEventArgs e)
        {
            try
            {
                bool isLicenseUpdated = _licenseController.ImportLicense();

                if (isLicenseUpdated)
                {
                    Process.Start(Process.GetCurrentProcess().MainModule.FileName);
                    Process.GetCurrentProcess().Kill();
                    _log.LogInformation("License imported and application restarted successfully.");
                }
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Error importing license and restarting application: {ErrorMessage}", ex.Message);
                MessageBox.Show("Failed to update license file. Please try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
