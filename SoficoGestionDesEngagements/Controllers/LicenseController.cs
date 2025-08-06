using SoficoGestionDesEngagements.AppSettings;
using SoficoGestionDesEngagements.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Win32;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Windows;

namespace SoficoGestionDesEngagements.Controllers
{
    public class LicenseController
    {
        private readonly ILogger<LicenseController> logger;
        private LicenseValidator _licenseValidator;
        string licenseFilePath;
        private readonly AppOptions appOptions;

        public LicenseController(ILogger<LicenseController> logger, LicenseValidator licenseValidator, IOptions<AppOptions> appOptions)
        {
            this.logger = logger;
            this.appOptions = appOptions.Value;

            this._licenseValidator = licenseValidator;
            var appName = AppDomain.CurrentDomain.FriendlyName; // App Name
            var appDirectory = AppDomain.CurrentDomain.BaseDirectory; // App base directory
            licenseFilePath = Path.Combine(appDirectory, $"{appName}.lic");
        }

        public LicenseData LoadLicense()
        {
            string licenseStatus = GetLicStatus();

            if (!licenseStatus.StartsWith("Valid") && !licenseStatus.StartsWith("Expired"))
            {
                return new LicenseData();
            }

            try
            {
                var lines = File.ReadAllLines(licenseFilePath);

                var licenseData = new LicenseData
                {
                    SoftwareName = lines[0].Split('_')[1],
                    Version = lines[1].Split('_')[1],
                    Customer = lines[2].Split('_')[1],
                    FromDate = DateTime.ParseExact(lines[3].Split('_')[1], "ddMMyyyy", CultureInfo.InvariantCulture),
                    UntilDate = DateTime.ParseExact(lines[4].Split('_')[1], "ddMMyyyy", CultureInfo.InvariantCulture),
                    Hash = lines[5]
                };

                return licenseData;
            }
            catch (FileNotFoundException ex)
            {
                logger.LogError(ex, $"The license file '{licenseFilePath}' was not found.");
                return new LicenseData();
            }
            catch (FormatException ex)
            {
                logger.LogError(ex, "The dates in the license file are not in the expected format (ddMMyyyy).");
                return new LicenseData();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"An error occurred while loading the license file: {ex.Message}");
                return new LicenseData();
            }
        }
        public string GetLicStatus()
        {
            return _licenseValidator.Status;
        }
        public int GetLicenseRemainingDays()
        {
            return _licenseValidator.remainingDays;
        }

        public void SendRenewalEmail(List<KeyValue_D4L> keyValueList)
        {
            try
            {
                string softwareName = (string)(keyValueList.FirstOrDefault(kv => kv.Key == "Software Name")?.Value ?? "Software name not found");
                string customerName = (string)(keyValueList.FirstOrDefault(kv => kv.Key == "Customer")?.Value ?? "Customer name not found");

                var body = new StringBuilder();
                body.AppendLine("Hello,");
                body.AppendLine();
                body.AppendLine("Could you please renew the following license :");
                body.AppendLine();
                body.AppendLine("--- License Details ---");

                foreach (var kv in keyValueList)
                {
                    body.AppendLine($"{kv.Key}: {kv.Value}");
                }

                string subject = $"License Renewal Request ##{customerName}## [{softwareName}]";
                string encodedSubject = WebUtility.UrlEncode(subject).Replace("+", "%20");
                string encodedBody = WebUtility.UrlEncode(body.ToString()).Replace("+", "%20");

                string mailto = $"mailto:dev@dev4log.com,calldesk@ibgraf.com?subject={encodedSubject}&body={encodedBody}";
                if (appOptions.External)
                {
                    mailto = $"mailto:calldesk@ibgraf.com?subject={encodedSubject}&body={encodedBody}";

                }

                Process.Start(new ProcessStartInfo(mailto) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to open the default email client. Error: {ErrorMessage}", ex.Message);
                throw new Exception($"Error opening mail client: {ex.Message}");
            }

        }
        internal bool ImportLicense()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "License Files (*.lic)|*.lic|All Files (*.*)|*.*",
                FilterIndex = 1
            };

            if (openFileDialog.ShowDialog() == true)
            {
                string selectedFilePath = openFileDialog.FileName;
                string licenseStatus = _licenseValidator.GetLicenseStatusFromFile(selectedFilePath);

                if (!licenseStatus.StartsWith("Valid"))
                {
                    MessageBoxResult result = MessageBox.Show("License seems not valid.\nAre you sure you want to continue ?", "Invalid License", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                    if (result == MessageBoxResult.No)
                    {
                        return false;
                    }
                }

                // Get current license file path
                var appName = AppDomain.CurrentDomain.FriendlyName;
                var appDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string licenseFilePath = Path.Combine(appDirectory, $"{appName}.lic");

                try
                {
                    File.Copy(selectedFilePath, licenseFilePath, true);
                    logger.LogInformation("License file successfully updated at {LicenseFilePath}.", licenseFilePath);
                    MessageBox.Show("License file successfully updated", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    return true;
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Failed to update the license file at {LicenseFilePath}. Error: {ErrorMessage}", licenseFilePath, ex.Message);
                    MessageBox.Show("An error occurred while updating the license file", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
            }

            return false;
        }
    }
}
