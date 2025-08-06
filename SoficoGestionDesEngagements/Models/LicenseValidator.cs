using D4L.License.Enums;
using D4L.License.Models;
using D4L.License.Services.License;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Reflection;

namespace SoficoGestionDesEngagements.Models
{
    public class LicenseValidator
    {
        private readonly ILicenseService _licenseService;
        private readonly ILogger<LicenseValidator> _logger;
        public string Status { get; private set; }
        public int remainingDays { get; private set; }
        

        public LicenseValidator(ILicenseService licenseService, ILogger<LicenseValidator> logger)
        {
            _licenseService = licenseService;
            _logger = logger;
            GetLicenseStatus();
        }
        string Password = "friTgJjdxEEMuKH14GC2cQgZu0y5MgFK0So4SIPjcDw=";
        string Salt = "26o3ocaSwEw3GV6AxabC8A==";
        public string GetLicenseStatus()
        {
            try
            {
                _logger.LogInformation("1. Start validating the license");

                LicenseResult result = _licenseService.ValidateLicenseFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, Assembly.GetEntryAssembly()!.GetName().Name + ".lic"),Salt,Password);
                _logger.LogInformation("2. License file validated with status {LicenseStatus}", result.LicenseStatus);

                switch (result.LicenseStatus)
                {
                    case LicenseStatus.Valid:
                         remainingDays = (result.ExpiresOn - DateTime.Now).Days;
                        _logger.LogInformation("3. The license is valid for {RemainingDays} days.", remainingDays);
                        if (remainingDays > 0)
                        {
                            Status = $"Valid - Remaining time: {remainingDays} days";
                        }
                        else
                        {
                            Status = $"Expired - Time elapsed: {-remainingDays} days";
                        }
                        break;
                    case LicenseStatus.Invalid:
                        _logger.LogError("3. Invalid license.");
                        Status = "Invalid";
                        break;
                    case LicenseStatus.Expired:
                        _logger.LogError("3. License expired ({ExpiresOn}), please renew it from the license menu.", result.ExpiresOn);
                        Status = "Expired";
                        break;
                    default:
                        Status = "Invalid";
                        break;
                }
            }
            catch (FileNotFoundException)
            {
                _logger.LogError("2. License file not found.");
                Status = "Invalid";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while validating the license."+ex);
                Status = "Invalid";
            }

            return Status;
        }

        public string GetLicenseStatusFromFile(string licenseFilePath)
        {
            string status = "Invalid";
            try
            {
                _logger.LogInformation("GetLicenseStatusFromFile - Start validating the license from path {LicenseFilePath}", licenseFilePath);

                LicenseResult result = _licenseService.ValidateLicenseFile(licenseFilePath, Salt, Password);
                _logger.LogInformation("GetLicenseStatusFromFile - License file validated with status {LicenseStatus}", result.LicenseStatus);

                switch (result.LicenseStatus)
                {
                    case LicenseStatus.Valid:
                        int remainingDays = (result.ExpiresOn - DateTime.Now).Days;
                        _logger.LogInformation("GetLicenseStatusFromFile - The license is valid for {RemainingDays} days.", remainingDays);
                        if (remainingDays > 0)
                        {
                            status = $"Valid - Remaining time: {remainingDays} days";
                        }
                        else
                        {
                            status = $"Expired - Time elapsed: {-remainingDays} days";
                        }
                        break;
                    case LicenseStatus.Invalid:
                        _logger.LogError("GetLicenseStatusFromFile - Invalid license.");
                        break;
                    case LicenseStatus.Expired:
                        _logger.LogError("GetLicenseStatusFromFile - License expired ({ExpiresOn}), please renew it from the license menu.", result.ExpiresOn);
                        status = "Expired";
                        break;
                }
            }
            catch (FileNotFoundException)
            {
                _logger.LogError("GetLicenseStatusFromFile - License file not found at path {LicenseFilePath}.", licenseFilePath);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetLicenseStatusFromFile - An error occurred while validating the license: " + ex.Message);
            }

            return status;
        }


    }
}
