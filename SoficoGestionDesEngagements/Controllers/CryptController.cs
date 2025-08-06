using D4L.Encryption.Aes.Services.Aes;
using Microsoft.Extensions.Logging;
using System;
using System.Security.Cryptography;

namespace SoficoGestionDesEngagements.Controllers
{
    public class CryptController
    {
        private readonly ILogger<CryptController> _log;
        private readonly IAesService _aesService;
        private readonly byte[] _key;
        private readonly byte[] _iv;

        public CryptController(IAesService aesService, ILogger<CryptController> log)
        {
            _aesService = aesService;
            _key = HexStringToByteArray("EF7A2E983C019B2B1054C13AFE4D2DBBA55AC81703667B45693E9479D89E6711");
            _iv = HexStringToByteArray("E1F2565104EACF3C30E087F3337117E4");
            


            _log = log;
        }

        private byte[] HexStringToByteArray(string hex)
        {
            byte[] bytes = new byte[hex.Length / 2];
            for (int i = 0; i < bytes.Length; i++)
            {
                bytes[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            }
            return bytes;
        }

        public string EncryptText(string nonEncryptedText)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(nonEncryptedText))
                {
                    byte[] cipherText = _aesService.Encrypt(nonEncryptedText, _key, _iv);
                    return BitConverter.ToString(cipherText).Replace("-", "");
                }
                return string.Empty;
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Error occurred during encryption.");
                throw;
            }
        }

        public string DecryptText(string encryptedText)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(encryptedText))
                {
                    byte[] cipherText = HexStringToByteArray(encryptedText);
                    return _aesService.Decrypt(cipherText, _key, _iv);
                }
                return string.Empty;
            }
            catch (FormatException ex)
            {
                _log.LogError(ex, "Error occurred during decryption: Invalid format.");
                throw new FormatException("The encrypted text is not in the expected format.", ex);
            }
            catch (CryptographicException ex)
            {
                _log.LogError(ex, "Error occurred during decryption: Cryptographic exception.");
                throw new CryptographicException("Decryption failed. Make sure the encrypted text is correct.", ex);
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Unexpected error occurred during decryption.");
                throw new Exception($"An unexpected error occurred: {ex.Message}", ex);
            }
        }
    }
}
