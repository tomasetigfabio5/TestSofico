using D4L.Encryption.Aes.Services.Aes;
using SoficoGestionDesEngagements.Controllers;
using System.ComponentModel;
using System.Reflection;
using System.Windows;
using System.Windows.Input;

namespace SoficoGestionDesEngagements.GUI
{
    /// <summary>
    /// Logique d'interaction pour Window1.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        MainController _mainController;


        public MainWindow(MainController c)
        {
            InitializeComponent();
            _mainController = c;
            _mainController.Init(this);
        }

        private void button_Connect_Click(object sender, RoutedEventArgs e)
        {
            _mainController.DisplayWindow("Connect");
        }

        private void button_Home_Click(object sender, RoutedEventArgs e)
        {
            _mainController.DisplayWindow("Home");
        }

        private void button_Licenses_Click(object sender, RoutedEventArgs e)
        {
            _mainController.DisplayWindow("License");

        }

        private void button_Logs_Click(object sender, RoutedEventArgs e)
        {
            _mainController.DisplayWindow("Logs");

        }

        private void button_Configs_Click(object sender, RoutedEventArgs e)
        {
            _mainController.DisplayWindow("Configs");

        }

        private void button_Close_Click(object sender, RoutedEventArgs e)
        {
            _mainController.Exit();
        }
        protected override void OnClosing(CancelEventArgs e)
        {
            base.OnClosing(e);
            _mainController.Exit();
        }
        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            this.DragMove();
        }

        private void button_Bug_Click(object sender, RoutedEventArgs e)
        {
            _mainController.DisplayWindow("Bug");
        }
    }
}
