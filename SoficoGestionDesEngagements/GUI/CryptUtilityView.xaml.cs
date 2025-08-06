using SoficoGestionDesEngagements.Controllers;
using MaterialDesignThemes.Wpf;
using Microsoft.Extensions.Logging;
using System;
using System.Security.Cryptography;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SoficoGestionDesEngagements.GUI
{
    public partial class CryptUtilityView : Window
    {
        private readonly ILogger<CryptUtilityView> _log;
        private readonly CryptController _cryptController;
        private SnackbarMessageQueue myMessageQueue;

        private void Window_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            Console.WriteLine($"Nouvelle taille de la fenêtre : Largeur = {this.ActualWidth}, Hauteur = {this.ActualHeight}");
        }
        public CryptUtilityView(ILogger<CryptUtilityView> log, CryptController cryptController)
        {
            InitializeComponent();
            _log = log;
            _cryptController = cryptController;
            myMessageQueue = new SnackbarMessageQueue(TimeSpan.FromMilliseconds(2000));
            MySnackbar.MessageQueue = myMessageQueue;
        }

        private void EncryptText()
        {
            string nonEncryptedText = nonEncryptedTextBox.Text;
            encryptedTextBox.Text = _cryptController.EncryptText(nonEncryptedText);
            _log.LogInformation("Text encrypted successfully.");
        }

        private void DecryptText()
        {
            try
            {
                string encryptedText = encryptedTextBox.Text;
                nonEncryptedTextBox.Text = _cryptController.DecryptText(encryptedText);
                _log.LogInformation("Text decrypted successfully.");
            }
            catch (FormatException ex)
            {
                _log.LogError(ex, "Decryption error: {ErrorMessage}", ex.Message);
                MessageBox.Show("Invalid decryption. Please check the input and try again.", "Decryption Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (CryptographicException ex)
            {
                _log.LogError(ex, "Decryption error: {ErrorMessage}", ex.Message);
                MessageBox.Show("Decryption failed. Please try again with valid input.", "Decryption Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "An unexpected error occurred: {ErrorMessage}", ex.Message);
                MessageBox.Show("Unexpected error. Please try again later.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EncryptButton_Click(object sender, RoutedEventArgs e)
        {
            EncryptText();
        }

        private void DecryptButton_Click(object sender, RoutedEventArgs e)
        {
            DecryptText();
        }

        private void EncryptedTextBox_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(encryptedTextBox.Text))
            {
                Clipboard.SetText(encryptedTextBox.Text);
                myMessageQueue.Enqueue("The encrypted field has been copied to the clipboard");
                _log.LogInformation("Encrypted text copied to clipboard.");
            }
        }
    }
}
