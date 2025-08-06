using SoficoGestionDesEngagements.Controllers;
using SoficoGestionDesEngagements.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;

namespace SoficoGestionDesEngagements.GUI
{
    public partial class EditSettingsView : Window
    {
        private readonly SettingsController _settingsController;
        private readonly IServiceProvider _serviceProvider;
        private List<KeyValue_D4L> _originalKeyValuePairs;
        private const string Password = "fargbi.123";
        private readonly SettingsView _settingsView;
        private CryptUtilityView? _cryptUtilityView;



        public EditSettingsView(SettingsController settingsController, List<KeyValue_D4L> originalKeyValuePairs, SettingsView settingsView)
        {
            InitializeComponent();
            _settingsController = settingsController;
            _originalKeyValuePairs = originalKeyValuePairs;
            _serviceProvider = settingsView._serviceProvider;
            DataContext = DeepCopy(_originalKeyValuePairs);
            _settingsView = settingsView;

        }

        private void OnLoginButtonClicked(object sender, RoutedEventArgs e)
        {
            if (passwordBox.Password == Password)
            {
                LoginPanel.Visibility = Visibility.Collapsed;
                EditPanel.Visibility = Visibility.Visible;
                EditPanelFooter.Visibility = Visibility.Visible;
                QuitButton.Visibility = Visibility.Collapsed;

                //redim et centrer
                this.Height = 600;
                this.Width = 450;
                this.MinHeight = 600;
                this.MinWidth = 380;
                double screenWidth = SystemParameters.PrimaryScreenWidth;
                double screenHeight = SystemParameters.PrimaryScreenHeight;
                this.Left = (screenWidth - this.Width) / 2;
                this.Top = (screenHeight - this.Height) / 2;
            }
            else
            {
                errorTextBlock.Text = "Incorrect password. Please try again.";
                errorTextBlock.Visibility = Visibility.Visible;
            }
        }

        private void OnQuitButtonClicked(object sender, RoutedEventArgs e)
        {
            this.Close();
        }


        private void Crypt_Click(object sender, RoutedEventArgs e)
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                _cryptUtilityView = scope.ServiceProvider.GetRequiredService<CryptUtilityView>();

                double leftPosition = this.Left - _cryptUtilityView.Width - 10;
                if (leftPosition < 0)
                {
                    leftPosition = this.Left + this.Width + 10;
                }

                _cryptUtilityView.Left = leftPosition;
                _cryptUtilityView.Top = this.Top;

                _cryptUtilityView.Show();
            }
        }


        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var modifiedData = (List<KeyValue_D4L>)DataContext;
                _settingsController.SaveSettings(modifiedData);
                _originalKeyValuePairs = DeepCopy(modifiedData);

                MessageBox.Show("Settings saved successfully.");
                if (_settingsView != null)
                {
                    _settingsView.UpdateSettings(modifiedData);
                }

                if (_cryptUtilityView != null && _cryptUtilityView.IsVisible)
                {
                    _cryptUtilityView.Close();
                }
                this.Close();
            }
            catch (FormatException ex)
            {
                Revert_Click(null, null);
                MessageBox.Show(ex.Message + " Values have been reverted.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving settings: " + ex.Message);
            }
        }

        private List<KeyValue_D4L> DeepCopy(List<KeyValue_D4L> originalList)
        {
            var newList = new List<KeyValue_D4L>();
            foreach (var item in originalList)
            {
                newList.Add(new KeyValue_D4L { Key = item.Key, Value = item.Value });
            }
            return newList;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to cancel?\nAll unsaved changes will be lost.", "Cancel", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                this.Close();
            }
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            this.DragMove();
        }

        private void Revert_Click(object? sender, RoutedEventArgs? e)
        {
            DataContext = DeepCopy(_originalKeyValuePairs);
        }
    }
}
