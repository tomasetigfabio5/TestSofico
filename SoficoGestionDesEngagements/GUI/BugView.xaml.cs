using SoficoGestionDesEngagements.AppSettings;
using SoficoGestionDesEngagements.Controllers;
using SoficoGestionDesEngagements.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace SoficoGestionDesEngagements.GUI
{
    /// <summary>
    /// Logique d'interaction pour BugView.xaml
    /// </summary>
    public partial class BugView : UserControl
    {
        private readonly LogController _logController;
        private readonly LicenseController _licenseController;
        private readonly ILogger<BugView> logger;

        private List<LogEntry>? _allLogEntries;
        private LicenseData? _licenseData;

        private readonly AppOptions appOptions;

        public BugView(LogController logController, LicenseController licenseController, IOptions<AppOptions> appOptions, ILogger<BugView> logger)
        {
            _logController = logController;
            _licenseController = licenseController;
            this.appOptions = appOptions.Value;
            this.logger = logger;

            InitializeComponent();

            try
            {
                logger.LogInformation("Initializing BugView.");

                var allLogEntries = _logController.GetLogEntriesWithPrefix("Errors");
                _allLogEntries = allLogEntries.OrderByDescending(entry => entry.Timestamp).Take(2).ToList();
                _licenseData = _licenseController.LoadLicense();

                LoadText(this.appOptions.External);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error initializing BugView.");
                MessageBox.Show("An error occurred while initializing the view. Please try again later.");
            }
        }

        private void LoadText(bool external)
        {
            try
            {
                logger.LogInformation("Loading text based on external setting: {External}", external);

                if (!external)
                {
                    FirstText.Text = "If you need help, the IBGraf group will be happy to assist you !";
                    SecondText.Text = "Our teams are available in Belgium and Luxembourg every business day of the year without exception, from 8:30 to 12:30 and from 13:30 to 17:30. If you would like to send us the error report, please insert a comment (optional) and click the \"Send Request\" button.\r\n";
                }
                else
                {
                    FirstText.Text = "If you need help, the IBGraf group will be happy to assist you !";
                    SecondText.Text = "Our teams are available. If you would like to send us the error report, please insert a comment (optional) and click the \"Send Request\" button.\r\n";
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error loading text for BugView.");
                MessageBox.Show("An error occurred while loading text. Please try again later.");
            }
        }

        private void Help_click(object sender, RoutedEventArgs e)
        {
            try
            {
                logger.LogInformation("Help button clicked.");

                var toAddresses = "dev@dev4log.com,calldesk@ibgraf.com";
                string subject = $"Bug reporting ##{_licenseData.Customer}## [{_licenseData.SoftwareName}]";

                if (appOptions.External)
                {
                    toAddresses = "calldesk@ibgraf.com";
                }

                var body = new StringBuilder();
                body.AppendLine("Hello,");
                body.AppendLine();
                if (!string.IsNullOrWhiteSpace(AdditionalInfoTextBox.Text))
                {
                    body.AppendLine("--- Additional Information ---");
                    body.AppendLine(AdditionalInfoTextBox.Text);
                    body.AppendLine();
                }
                body.AppendLine("--- License Details ---");
                body.AppendLine($"Customer Name : {_licenseData.Customer}");
                body.AppendLine($"Software Name : {_licenseData.SoftwareName}");
                body.AppendLine($"Assembly Name : {Assembly.GetExecutingAssembly().GetName().Name}");
                body.AppendLine($"Version : {_licenseData.Version}");
                body.AppendLine($"End date : {_licenseData.UntilDate.ToString("d")}");
                body.AppendLine();

                if (_allLogEntries.Count == 0)
                {
                    body.AppendLine("No logs available.");
                }
                else
                {
                    for (int i = 0; i < _allLogEntries.Count; i++)
                    {
                        var logEntry = _allLogEntries[i];

                        body.AppendLine($"--- Log Entry {i + 1} ---");
                        body.AppendLine($"Timestamp: {logEntry.Timestamp.ToString("d")}");
                        body.AppendLine($"Log Level: {logEntry.LogLevel}");
                        body.AppendLine($"Short Message: {logEntry.ShortMessage}");
                        body.AppendLine("Full Message:");
                        body.AppendLine(logEntry.FullMessage);
                        body.AppendLine();
                    }
                }

                body.AppendLine("Thank you for your help!");

                var mailto = $"mailto:{toAddresses}?subject={Uri.EscapeDataString(subject)}&body={Uri.EscapeDataString(body.ToString())}";

                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = mailto,
                    UseShellExecute = true
                };
                System.Diagnostics.Process.Start(psi);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error while attempting to send email.");
                MessageBox.Show("An error occurred while trying to open the mail application. Please try again later.");
            }
        }
    }
}
