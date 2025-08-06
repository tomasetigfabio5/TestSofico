using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using SoficoGestionDesEngagements.Models;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Events;
using SoficoGestionDesEngagements.Controllers;


namespace SoficoGestionDesEngagements.Controllers
{
    public class LogController
    {
        private readonly string _logDirectory;
        private readonly ILogger<HomeController> _log;

        public LogController(ILogger<HomeController> logger)
        {
            _log = logger;
            _logDirectory = InitializeLogDirectory();
        }

        private string InitializeLogDirectory()
        {
            var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            var logDirectory = Path.Combine(baseDirectory, "Logs");

            if (!Directory.Exists(logDirectory))
            {
                Directory.CreateDirectory(logDirectory);
                _log.LogInformation("Log directory created at: {LogDirectory}", logDirectory);
            }
            else
            {
                _log.LogInformation("Log directory already exists at: {LogDirectory}", logDirectory);
            }
            return logDirectory;
        }

        public List<LogEntry> GetLogEntriesWithPrefix(string prefix)
        {
            var logEntries = new List<LogEntry>();
            var logFiles = GetLogFilesWithPrefix(prefix);

            foreach (var logFile in logFiles)
            {
                var logFilePath = Path.Combine(_logDirectory, logFile.Name);
                var timestamp = logFile.LastModified.Date;
                var logLevel = Path.GetFileNameWithoutExtension(logFile.Name);

                using (var fs = new FileStream(logFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (var reader = new StreamReader(fs))
                {
                    var fullMessage = reader.ReadToEnd().Trim();

                    if (!string.IsNullOrEmpty(fullMessage))
                    {
                        var lines = fullMessage.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);

                        var shortMessage = lines.Length > 0 ? lines[0] : string.Empty;

                        var logEntry = new LogEntry
                        {
                            Timestamp = timestamp,
                            LogLevel = logLevel,
                            ShortMessage = shortMessage,
                            FullMessage = fullMessage
                        };

                        logEntries.Add(logEntry);
                    }
                    else
                    {
                        var logEntry = new LogEntry
                        {
                            Timestamp = timestamp,
                            LogLevel = logLevel,
                            ShortMessage = string.Empty,
                            FullMessage = string.Empty
                        };

                        logEntries.Add(logEntry);
                    }
                }
            }

            return logEntries.OrderByDescending(entry => entry.Timestamp).ToList();
        }

        public List<LogFile> GetLogFilesWithPrefix(string prefix)
        {
            if (string.IsNullOrWhiteSpace(prefix))
            {
                _log.LogWarning("Invalid prefix provided for log file search.");

                throw new ArgumentException("Le préfixe ne peut pas être vide ou nul.", nameof(prefix));
            }

            var searchPattern = prefix.Equals("all", StringComparison.OrdinalIgnoreCase) || prefix.Equals("other", StringComparison.OrdinalIgnoreCase)
                ? "*.txt"
                : $"{prefix}*.txt";

            var logFiles = new List<LogFile>();

            if (Directory.Exists(_logDirectory))
            {
                var files = Directory.GetFiles(_logDirectory, searchPattern);

                foreach (var file in files)
                {
                    var fileName = Path.GetFileNameWithoutExtension(file).ToLower();

                    if (prefix.Equals("other", StringComparison.OrdinalIgnoreCase) &&
                        (fileName.StartsWith("error") || fileName.StartsWith("information") || fileName.StartsWith("warning")))
                    {
                        continue;
                    }

                    var logFile = new LogFile
                    {
                        Name = Path.GetFileName(file),
                        IsSelected = false,
                        LastModified = File.GetLastWriteTime(file)
                    };

                    logFiles.Add(logFile);
                }
            }
            else
            {
                _log.LogWarning("Log directory does not exist: {LogDirectory}", _logDirectory);
            }

            return logFiles.OrderByDescending(entry => entry.LastModified).ToList();
        }




        public void ExportSelectedFiles(List<LogFile> selectedFiles, string zipFilePath)
        {
            string tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(tempDir);

            try
            {
                using (var zip = ZipFile.Open(zipFilePath, ZipArchiveMode.Create))
                {
                    foreach (var file in selectedFiles)
                    {
                        var originalPath = Path.Combine(_logDirectory, file.Name);

                        // Créer une copie temp car prob de droits
                        var tempPath = Path.Combine(tempDir, file.Name);
                        File.Copy(originalPath, tempPath, overwrite: true);

                        // Ajouter la temp au fichier ZIP
                        zip.CreateEntryFromFile(tempPath, file.Name);
                    }
                }
            }
            finally
            {
                // Nettoyer temp
                if (Directory.Exists(tempDir))
                {
                    Directory.Delete(tempDir, recursive: true);
                }
            }
        }



    }
}
