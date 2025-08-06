using SoficoGestionDesEngagements.AppSettings;
using SoficoGestionDesEngagements.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows;

namespace SoficoGestionDesEngagements.Controllers
{
    public class SettingsController
    {
        private readonly AppOptions appOptions;
        private readonly ILogger<SettingsController> logger;
        private readonly string filePath;

        public SettingsController(IOptions<AppOptions> appOptions, ILogger<SettingsController> logger)
        {
            this.appOptions = appOptions.Value;
            this.logger = logger;
            filePath = "appsettings.json";
        }

        public AppOptions GetSettings()
        {
            return appOptions;
        }

        public List<KeyValue_D4L> GetKeyValueList()
        {
            return appOptions.ToKeyValueList();
        }

        public void SaveSettings(List<KeyValue_D4L> keyValuePairs)
        {
            try
            {
                appOptions.UpdateFromKeyValues(keyValuePairs);
                keyValuePairs = appOptions.ToKeyValueList();

                var lines = ModifyFileLines(keyValuePairs);

                WriteLinesToFile(lines);

                SaveToRootDirectory(string.Join("\n", lines));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An unexpected error occurred while saving settings.");
                MessageBox.Show("An unexpected error occurred.\nPlease try again or contact support.");
            }
        }

        private List<string> ModifyFileLines(List<KeyValue_D4L> keyValuePairs)
        {
            var lines = File.ReadAllLines(filePath).ToList();
            var modifiedKeys = keyValuePairs.ToDictionary(kvp => kvp.Key, kvp => kvp.Value);

            for (int i = 0; i < lines.Count; i++)
            {
                var line = lines[i];
                foreach (var key in modifiedKeys.Keys)
                {
                    if (Regex.IsMatch(line, $"\"{key}\"\\s*:"))// check si la ligne contient la key
                    {
                        var newValue = JsonConvert.SerializeObject(modifiedKeys[key]);
                        lines[i] = Regex.Replace(line, $"\"{key}\"\\s*:\\s*[^,]*", $"\"{key}\": {newValue}");
                    }
                }
            }

            return lines;
        }

        private void WriteLinesToFile(List<string> lines)
        {
            File.WriteAllLines(filePath, lines);
        }

        private void SaveToRootDirectory(string formattedJson)
        {
            try
            {
                string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string rootDirectoryPath = Directory.GetParent(baseDirectory).Parent.Parent.FullName;
                string rootFilePath = Path.Combine(rootDirectoryPath, filePath);

                File.WriteAllText(rootFilePath, formattedJson);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error while saving to the root directory.");
            }
        }
    }
}
