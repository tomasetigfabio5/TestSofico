using Microsoft.AspNetCore.Mvc;
using NPOI.OpenXmlFormats.Vml;
using SoficoGestionDesEngagements.Controllers;
using SoficoGestionDesEngagements.Models;
using SoficoGestionDesEngagements.Services;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SoficoGestionDesEngagements.Views
{
    public partial class EngagementView : Window
    {
        private EngagementController engagementController;
        private ICommand _saveCommand;
        private ICommand _cancelCommand;

        public EngagementView(EngagementController _engagementController)
        {
            InitializeComponent();

            engagementController = _engagementController;
            SetupKeyboardShortcuts();
        }

        private async void InitializeApplication()
        {
            try
            {
                // Configuration de la connexion
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["BOB50"].ConnectionString;
                var context = new DatabaseContext(connectionString);
                var dataService = new AdvantageDataService(context);
                var validationService = new ValidationService();

                _controller = new EngagementController(dataService, validationService);

                // Événements
                _controller.CurrentEngagementChanged += OnCurrentEngagementChanged;
                _controller.EditModeChanged += OnEditModeChanged;
                _controller.ErrorOccurred += OnErrorOccurred;

                await _controller.InitializeAsync();
                UpdateButtonStates();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'initialisation: {ex.Message}", "Erreur",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SetupKeyboardShortcuts()
        {
            // Raccourcis clavier
            InputBindings.Add(new KeyBinding(new RelayCommand(_ => First_Click(null, null)),
                new KeyGesture(Key.D, ModifierKeys.Alt)));
            InputBindings.Add(new KeyBinding(new RelayCommand(_ => Previous_Click(null, null)),
                new KeyGesture(Key.P, ModifierKeys.Alt)));
            InputBindings.Add(new KeyBinding(new RelayCommand(_ => Next_Click(null, null)),
                new KeyGesture(Key.S, ModifierKeys.Alt)));
            InputBindings.Add(new KeyBinding(new RelayCommand(_ => Last_Click(null, null)),
                new KeyGesture(Key.F, ModifierKeys.Alt)));
            InputBindings.Add(new KeyBinding(new RelayCommand(_ => Search_Click(null, null)),
                new KeyGesture(Key.C, ModifierKeys.Alt)));
            InputBindings.Add(new KeyBinding(new RelayCommand(_ => Add_Click(null, null)),
                new KeyGesture(Key.A, ModifierKeys.Alt)));
            InputBindings.Add(new KeyBinding(new RelayCommand(_ => Delete_Click(null, null)),
                new KeyGesture(Key.E, ModifierKeys.Alt)));
            InputBindings.Add(new KeyBinding(new RelayCommand(_ => Save_Click(null, null)),
                new KeyGesture(Key.M, ModifierKeys.Alt)));
            InputBindings.Add(new KeyBinding(new RelayCommand(_ => Cancel_Click(null, null)),
                new KeyGesture(Key.Escape)));
            InputBindings.Add(new KeyBinding(new RelayCommand(_ => Print_Click(null, null)),
                new KeyGesture(Key.I, ModifierKeys.Alt)));
            InputBindings.Add(new KeyBinding(new RelayCommand(_ => History_Click(null, null)),
                new KeyGesture(Key.H, ModifierKeys.Alt)));
        }

        private void OnCurrentEngagementChanged(object sender, Engagement engagement)
        {
            if (engagement == null) return;

            // Mise à jour des champs
            AnneeTextBox.Text = engagement.Annee.ToString();
            NumeroTextBox.Text = engagement.NumeroSequence.ToString("0000");
            IndiceTextBox.Text = engagement.Indice;
            TypeComboBox.SelectedIndex = engagement.Type;
            StatutComboBox.SelectedIndex = engagement.Statut;
            DatePicker.SelectedDate = engagement.Date;
            OrigineComboBox.SelectedIndex = engagement.Origine;
            PrincipalTextBox.Text = engagement.Principal;
            AdjudicataireIdTextBox.Text = engagement.AdjudicataireId;
            AdjudicataireNomTextBox.Text = engagement.AdjudicataireNom;

            ChantierTextBox.Text = engagement.Chantier;
            SectionTextBox.Text = engagement.Section;
            NatureTextBox.Text = engagement.Nature;
            ComposantsTextBox.Text = engagement.Composants;
            CompteGeneralTextBox.Text = engagement.CompteGeneral;

            MontantHTVATextBox.Text = engagement.TotalHTva.ToString("F2");
            MontantTVATextBox.Text = engagement.TotalTva.ToString("F2");
            MontantTTCTextBox.Text = engagement.TotalTtc.ToString("F2");
            CautionnementTextBox.Text = engagement.Caution.ToString("F2");

            DebutExecutionDatePicker.SelectedDate = engagement.DateDebutExecution;
            DelaiExecutionTextBox.Text = engagement.DelaiExecution.ToString();
            TypeDelaiTextBox.Text = engagement.TypeDelaiExecution;

            DTMETTextBox.Text = engagement.DtMet;
            CSCTextBox.Text = engagement.Csc;
            NotesTextBox.Text = engagement.Notes;
        }

        private void OnEditModeChanged(object sender, EngagementController.EditMode mode)
        {
            switch (mode)
            {
                case EngagementController.EditMode.View:
                    ModeTextBlock.Text = "Consultation";
                    SetFieldsReadOnly(true);
                    break;
                case EngagementController.EditMode.Edit:
                    ModeTextBlock.Text = "Modification";
                    SetFieldsReadOnly(false);
                    break;
                case EngagementController.EditMode.Add:
                    ModeTextBlock.Text = "Ajout";
                    SetFieldsReadOnly(false);
                    ClearFields();
                    break;
            }
            UpdateButtonStates();
        }

        private void OnErrorOccurred(object sender, string error)
        {
            MessageBox.Show(error, "Erreur", MessageBoxButton.OK, MessageBoxImage.Warning);
            StatusTextBlock.Text = error;
        }

        private void UpdateButtonStates()
        {
            var canNavigate = _controller?.CanNavigate ?? false;
            var canSave = _controller?.CanSave ?? false;
            var canDelete = _controller?.CanDelete ?? false;

            FirstButton.IsEnabled = canNavigate;
            PreviousButton.IsEnabled = canNavigate;
            NextButton.IsEnabled = canNavigate;
            LastButton.IsEnabled = canNavigate;
            SearchButton.IsEnabled = canNavigate;
            AddButton.IsEnabled = canNavigate;
            DeleteButton.IsEnabled = canDelete;
            SaveButton.IsEnabled = canSave;
            CancelButton.IsEnabled = canSave;
        }

        private void SetFieldsReadOnly(bool isReadOnly)
        {
            // Champs toujours en lecture seule
            AdjudicataireNomTextBox.IsReadOnly = true;
            MontantTTCTextBox.IsReadOnly = true;

            // Champs modifiables selon le mode
            AnneeTextBox.IsReadOnly = isReadOnly;
            NumeroTextBox.IsReadOnly = isReadOnly;
            IndiceTextBox.IsReadOnly = isReadOnly;
            TypeComboBox.IsEnabled = !isReadOnly;
            StatutComboBox.IsEnabled = !isReadOnly;
            DatePicker.IsEnabled = !isReadOnly;
            OrigineComboBox.IsEnabled = !isReadOnly;
            PrincipalTextBox.IsReadOnly = isReadOnly;
            AdjudicataireIdTextBox.IsReadOnly = isReadOnly;

            ChantierTextBox.IsReadOnly = isReadOnly;
            SectionTextBox.IsReadOnly = isReadOnly;
            NatureTextBox.IsReadOnly = isReadOnly;
            ComposantsTextBox.IsReadOnly = isReadOnly;
            CompteGeneralTextBox.IsReadOnly = isReadOnly;

            MontantHTVATextBox.IsReadOnly = isReadOnly;
            MontantTVATextBox.IsReadOnly = isReadOnly;
            CautionnementTextBox.IsReadOnly = isReadOnly;

            DebutExecutionDatePicker.IsEnabled = !isReadOnly;
            DelaiExecutionTextBox.IsReadOnly = isReadOnly;
            TypeDelaiTextBox.IsReadOnly = isReadOnly;

            DTMETTextBox.IsReadOnly = isReadOnly;
            CSCTextBox.IsReadOnly = isReadOnly;
            NotesTextBox.IsReadOnly = isReadOnly;
        }

        private void ClearFields()
        {
            AnneeTextBox.Text = DateTime.Now.Year.ToString();
            NumeroTextBox.Text = "";
            IndiceTextBox.Text = "";
            TypeComboBox.SelectedIndex = 0;
            StatutComboBox.SelectedIndex = 0;
            DatePicker.SelectedDate = DateTime.Now;
            OrigineComboBox.SelectedIndex = 0;
            PrincipalTextBox.Text = "";
            AdjudicataireIdTextBox.Text = "";
            AdjudicataireNomTextBox.Text = "";

            ChantierTextBox.Text = "";
            SectionTextBox.Text = "";
            NatureTextBox.Text = "";
            ComposantsTextBox.Text = "";
            CompteGeneralTextBox.Text = "";

            MontantHTVATextBox.Text = "0.00";
            MontantTVATextBox.Text = "0.00";
            MontantTTCTextBox.Text = "0.00";
            CautionnementTextBox.Text = "0.00";

            DebutExecutionDatePicker.SelectedDate = null;
            DelaiExecutionTextBox.Text = "";
            TypeDelaiTextBox.Text = "";

            DTMETTextBox.Text = "";
            CSCTextBox.Text = "";
            NotesTextBox.Text = "";
        }

        // Gestion des événements
        private void First_Click(object sender, RoutedEventArgs e) => engagementController?.NavigateFirst();
        private void Previous_Click(object sender, RoutedEventArgs e) => engagementController?.NavigatePrevious();
        private void Next_Click(object sender, RoutedEventArgs e) => engagementController?.NavigateNext();
        private void Last_Click(object sender, RoutedEventArgs e) => engagementController?.NavigateLast();
        private void Add_Click(object sender, RoutedEventArgs e) => engagementController?.StartAdd();
        private void Cancel_Click(object sender, RoutedEventArgs e) => engagementController?.Cancel();

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            if (engagementController == null) return;
            await engagementController.SaveAsync();
        }

        //private async void Save_Click(object sender, RoutedEventArgs e)
        //{
        //    if (engagementController == null) return;

        //    // Récupération des valeurs depuis l'interface
        //    var engagement = engagementController.CurrentEngagement;
        //    if (engagement != null)
        //    {
        //        engagement.Annee = int.Parse(AnneeTextBox.Text);
        //        engagement.NumeroSequence = int.Parse(NumeroTextBox.Text);
        //        engagement.Indice = IndiceTextBox.Text;
        //        engagement.Type = TypeComboBox.SelectedIndex;
        //        engagement.Statut = StatutComboBox.SelectedIndex;
        //        engagement.Date = DatePicker.SelectedDate ?? DateTime.Now;
        //        engagement.Origine = OrigineComboBox.SelectedIndex;
        //        engagement.Principal = PrincipalTextBox.Text;
        //        engagement.AdjudicataireId = AdjudicataireIdTextBox.Text;
        //        engagement.AdjudicataireNom = AdjudicataireNomTextBox.Text;

        //        engagement.Chantier = ChantierTextBox.Text;
        //        engagement.Section = SectionTextBox.Text;
        //        engagement.Nature = NatureTextBox.Text;
        //        engagement.Composants = ComposantsTextBox.Text;
        //        engagement.CompteGeneral = CompteGeneralTextBox.Text;

        //        decimal.TryParse(MontantHTVATextBox.Text, out decimal htva);
        //        engagement.TotalHTva = htva;
        //        decimal.TryParse(MontantTVATextBox.Text, out decimal tva);
        //        engagement.TotalTva = tva;
        //        decimal.TryParse(CautionnementTextBox.Text, out decimal caution);
        //        engagement.Caution = caution;

        //        engagement.DateDebutExecution = DebutExecutionDatePicker.SelectedDate;
        //        int.TryParse(DelaiExecutionTextBox.Text, out int delai);
        //        engagement.DelaiExecution = delai;
        //        engagement.TypeDelaiExecution = TypeDelaiTextBox.Text;

        //        engagement.DtMet = DTMETTextBox.Text;
        //        engagement.Csc = CSCTextBox.Text;
        //        engagement.Notes = NotesTextBox.Text;
        //    }

        //    var success = await engagementController.SaveAsync();
        //    if (success)
        //    {
        //        StatusTextBlock.Text = "Enregistrement effectué avec succès";
        //    }
        //}


        private async void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (engagementController == null) return;
            await engagementController.DeleteAsync();
        }

        //private async void Delete_Click(object sender, RoutedEventArgs e)
        //{
        //    if (engagementController == null) return;

        //    var result = MessageBox.Show("Confirmez-vous la suppression de cet engagement ?",
        //        "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);

        //    if (result == MessageBoxResult.Yes)
        //    {
        //        var success = await engagementController.DeleteAsync();
        //        if (success)
        //        {
        //            StatusTextBlock.Text = "Suppression effectuée";
        //        }
        //    }
        //}

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Implémenter la fenêtre de recherche

            engagementController.Search();
            MessageBox.Show("Fonctionnalité de recherche à implémenter", "Information");
        }

        private async void SearchAdjudicataire_Click(object sender, RoutedEventArgs e)
        {
            if (engagementController == null || engagementController.CurrentEditMode == EngagementController.EditMode.View)
                return;

            var searchTerm = AdjudicataireIdTextBox.Text;
            var results = await engagementController.SearchFournisseurAsync(searchTerm);

            // TODO: Afficher une fenêtre de sélection avec les résultats
            if (results.Count > 0)
            {
                // Pour l'instant, on prend le premier résultat
                var firstResult = results[0];
                var id = firstResult.Split('-')[0].Trim();
                var fournisseur = await engagementController.GetFournisseurAsync(id);
                if (fournisseur != null)
                {
                    AdjudicataireIdTextBox.Text = fournisseur.Id;
                    AdjudicataireNomTextBox.Text = fournisseur.Nom;
                }
            }
        }

        private void Print_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Implémenter l'impression
            MessageBox.Show("Fonctionnalité d'impression à implémenter", "Information");
        }

        private void History_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Implémenter l'historique
            MessageBox.Show("Fonctionnalité d'historique à implémenter", "Information");
        }

        // Gestion des événements de saisie
        private void MontantHTVA_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            UpdateTotalTTC();
        }

        private void MontantTVA_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            UpdateTotalTTC();
        }

        private void UpdateTotalTTC()
        {
            if (decimal.TryParse(MontantHTVATextBox.Text, out decimal htva) &&
                decimal.TryParse(MontantTVATextBox.Text, out decimal tva))
            {
                MontantTTCTextBox.Text = (htva + tva).ToString("F2");
            }
        }
    }
}
