using D4L.ADS.Dao;
using D4L.Bob.Entities.Common;
using D4L.Bob.Repositories;
using D4L.Bob.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NPOI.OpenXmlFormats.Dml.Diagram;
using NPOI.SS.Formula.Functions;
using SoficoGestionDesEngagements.AppSettings;
using SoficoGestionDesEngagements.GUI;
using SoficoGestionDesEngagements.Models;
using SoficoGestionDesEngagements.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace SoficoGestionDesEngagements.Controllers
{
    public class EngagementController
    {
        public event EventHandler<string> ViewChangeRequest;

        private readonly ILogger<EngagementController> logger;
        private readonly AppOptions appOptions;
        private readonly IAdsDao AdsDao;
        private readonly IBobService BobService;
        private readonly IBobRepository BobRepository;
        private readonly ValidationService validationService;

        private EngagementView view;
        private HomeController HomeController;

        private List<Engagement> engagements;
        private int currentIndex = -1;
        private Engagement currentEngagement;
        private EditMode editMode = EditMode.View;

        public enum EditMode
        {
            View,
            Edit,
            Add
        }

        public EngagementController(
            IOptions<AppOptions> appOptions,
            ILogger<EngagementController> logger,
            IAdsDao adsDao,
            IBobService bobService,
            IBobRepository bobRepository,
            ValidationService validationService)
        {
            this.appOptions = appOptions.Value;
            this.logger = logger;
            this.AdsDao = adsDao;
            this.BobService = bobService;
            this.BobRepository = bobRepository;
            this.validationService = validationService;
        }

        /// <summary>
        /// LAUNCH VIEW AND INITIALIZE THE ENGAGEMENT VIEW
        /// </summary>
        internal void GetView(EngagementView engagementView, HomeController homeController)
        {
            this.view = engagementView;
            this.HomeController = homeController;
            this.view.WindowStartupLocation = WindowStartupLocation.CenterScreen;

            // Attacher les événements
            AttachViewEvents();

            // Initialiser les données
            InitializeAsync();
        }

        private void AttachViewEvents()
        {
            // Navigation
            view.FirstButton.Click += (s, e) => NavigateFirst();
            view.PreviousButton.Click += (s, e) => NavigatePrevious();
            view.NextButton.Click += (s, e) => NavigateNext();
            view.LastButton.Click += (s, e) => NavigateLast();

            // Actions
            view.AddButton.Click += (s, e) => StartAdd();
            //view.EditButton.Click += (s, e) => StartEdit();
            view.SaveButton.Click += (s, e) => SaveAsync();
            view.CancelButton.Click += (s, e) => Cancel();
            view.DeleteButton.Click += (s, e) => DeleteAsync();
            view.SearchButton.Click += (s, e) => Search();

            // Recherche fournisseur
            //view.SearchAdjudicataireButton.Click += (s, e) => SearchAdjudicataire();

            // Calcul automatique TTC
            view.MontantHTVATextBox.TextChanged += (s, e) => UpdateTotalTTC();
            view.MontantTVATextBox.TextChanged += (s, e) => UpdateTotalTTC();
        }

        private async void InitializeAsync()
        {
            try
            {
                logger.LogInformation("Initialisation de la vue Engagements");

                // Charger les engagements via ADS
                await LoadEngagements();

                if (engagements.Any())
                {
                    currentIndex = engagements.Count - 1;
                    LoadCurrentEngagement();
                }
                else
                {
                    StartAdd();
                }

                UpdateViewState();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erreur lors de l'initialisation");
                MessageBox.Show($"Erreur lors du chargement: {ex.Message}", "Erreur",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task LoadEngagements()
        {
            try
            {
                var query = @"
                    SELECT * FROM Engagements 
                    ORDER BY ENG_NUMERO";

                var dataTable = await AdsDao.ExecuteQueryAsync(query);
                engagements = new List<Engagement>();

                foreach (System.Data.DataRow row in dataTable.Rows)
                {
                    engagements.Add(MapRowToEngagement(row));
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erreur lors du chargement des engagements");
                throw;
            }
        }

        /// <summary>
        /// NAVIGATE TO FIRST RECORD
        /// </summary>
        internal void NavigateFirst()
        {
            if (editMode != EditMode.View || !engagements.Any()) return;

            currentIndex = 0;
            LoadCurrentEngagement();
        }

        /// <summary>
        /// NAVIGATE TO PREVIOUS RECORD
        /// </summary>
        internal void NavigatePrevious()
        {
            if (editMode != EditMode.View || currentIndex <= 0) return;

            currentIndex--;
            LoadCurrentEngagement();
        }

        /// <summary>
        /// NAVIGATE TO NEXT RECORD
        /// </summary>
        internal void NavigateNext()
        {
            if (editMode != EditMode.View || currentIndex >= engagements.Count - 1) return;

            currentIndex++;
            LoadCurrentEngagement();
        }

        /// <summary>
        /// NAVIGATE TO LAST RECORD
        /// </summary>
        internal void NavigateLast()
        {
            if (editMode != EditMode.View || !engagements.Any()) return;

            currentIndex = engagements.Count - 1;
            LoadCurrentEngagement();
        }

        /// <summary>
        /// START ADD MODE
        /// </summary>
        internal void StartAdd()
        {
            if (editMode != EditMode.View) return;

            currentEngagement = new Engagement
            {
                Annee = DateTime.Now.Year,
                Date = DateTime.Now,
                Statut = 0,
                Type = 0
            };

            // Générer le prochain numéro
            currentEngagement.NumeroSequence = GetNextEngagementNumber(DateTime.Now.Year);

            editMode = EditMode.Add;
            LoadEngagementToView();
            UpdateViewState();
        }

        /// <summary>
        /// START EDIT MODE
        /// </summary>
        internal void StartEdit()
        {
            if (editMode != EditMode.View || currentEngagement == null) return;

            editMode = EditMode.Edit;
            UpdateViewState();
        }

        /// <summary>
        /// SAVE ENGAGEMENT
        /// </summary>
        internal async Task SaveAsync()
        {
            if (editMode == EditMode.View) return;

            try
            {
                // Récupérer les valeurs depuis la vue
                UpdateEngagementFromView();

                // Validation
                var errors = validationService.ValidateEngagement(currentEngagement);
                if (errors.Any())
                {
                    MessageBox.Show(string.Join("\n", errors), "Erreurs de validation",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (editMode == EditMode.Add)
                {
                    await InsertEngagement();
                    engagements.Add(currentEngagement);
                    currentIndex = engagements.Count - 1;
                }
                else
                {
                    await UpdateEngagement();
                    engagements[currentIndex] = currentEngagement;
                }

                editMode = EditMode.View;
                UpdateViewState();

                MessageBox.Show("Enregistrement effectué avec succès", "Succès",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erreur lors de l'enregistrement");
                MessageBox.Show($"Erreur lors de l'enregistrement: {ex.Message}", "Erreur",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


          /// <summary>
        /// CANCEL CURRENT OPERATION
        /// </summary>
        internal void Cancel()
        {
            if (editMode == EditMode.View) return;

            if (editMode == EditMode.Add && engagements.Any())
            {
                currentIndex = engagements.Count - 1;
                LoadCurrentEngagement();
            }
            else if (editMode == EditMode.Edit)
            {
                LoadCurrentEngagement();
            }

            editMode = EditMode.View;
            UpdateViewState();
        }

        /// <summary>
        /// DELETE CURRENT ENGAGEMENT
        /// </summary>
        internal async Task DeleteAsync()
        {
            if (editMode != EditMode.View || currentEngagement == null) return;

            try
            {
                if (currentEngagement.Statut != 0)
                {
                    MessageBox.Show("Impossible de supprimer un engagement qui n'est pas en attente",
                        "Erreur", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Vérifier s'il existe des factures
                if (await HasFactures(currentEngagement.Numero))
                {
                    MessageBox.Show("Impossible de supprimer: il existe des factures pour cet engagement",
                        "Erreur", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var result = MessageBox.Show("Confirmez-vous la suppression de cet engagement ?",
                    "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result != MessageBoxResult.Yes) return;

                await DeleteEngagement();
                engagements.RemoveAt(currentIndex);

                if (engagements.Any())
                {
                    if (currentIndex >= engagements.Count)
                        currentIndex = engagements.Count - 1;
                    LoadCurrentEngagement();
                }
                else
                {
                    StartAdd();
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erreur lors de la suppression");
                MessageBox.Show($"Erreur lors de la suppression: {ex.Message}", "Erreur",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        /// <summary>
        /// SEARCH ENGAGEMENT
        /// </summary>
        internal void Search(string searchTerm)
        {
            List<Engagement> listEngagements = new List<Engagement>();

            var data = new List<object>();
            foreach (Engagement eng in listEngagements)
            {
                data.Add(new Engagement { Numero = eng.Numero, Chantier = eng.Chantier, TotalTtc = eng.TotalTtc });
            }

            var columns = new List<ColumnDefinition>
            {
                new ColumnDefinition("Numero", "N° Engagement", 100),
                new ColumnDefinition("Chantier", "Chantier", 200),
                new ColumnDefinition("TotalTtc", "TotalTtc (€)", 100)
            };

            var window = new SearchWindow(data, columns);
            window.Show();
        }


        /// <summary>
        /// SEARCH ADJUDICATAIRE
        /// </summary>
        internal async void SearchAdjudicataire()
        {
            if (editMode == EditMode.View) return;

            try
            {
                var searchTerm = view.AdjudicataireIdTextBox.Text;

                // Utiliser BOB Service pour rechercher
                var suppliers = await BobService.SearchSuppliersAsync(searchTerm);

                if (suppliers.Any())
                {
                    // TODO: Afficher une fenêtre de sélection
                    var firstSupplier = suppliers.First();
                    view.AdjudicataireIdTextBox.Text = firstSupplier.Id;
                    view.AdjudicataireNomTextBox.Text = firstSupplier.Name;
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erreur lors de la recherche fournisseur");
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadCurrentEngagement()
        {
            currentEngagement = engagements[currentIndex];
            LoadEngagementToView();
            UpdateRecordCounter();
        }

        private void LoadEngagementToView()
        {
            if (currentEngagement == null) return;

            view.AnneeTextBox.Text = currentEngagement.Annee.ToString();
            view.NumeroTextBox.Text = currentEngagement.NumeroSequence.ToString("0000");
            view.IndiceTextBox.Text = currentEngagement.Indice;
            view.TypeComboBox.SelectedIndex = currentEngagement.Type;
            view.StatutComboBox.SelectedIndex = currentEngagement.Statut;
            view.DatePicker.SelectedDate = currentEngagement.Date;
            view.OrigineComboBox.SelectedIndex = currentEngagement.Origine;
            view.PrincipalTextBox.Text = currentEngagement.Principal;
            view.AdjudicataireIdTextBox.Text = currentEngagement.AdjudicataireId;
            view.AdjudicataireNomTextBox.Text = currentEngagement.AdjudicataireNom;

            view.ChantierTextBox.Text = currentEngagement.Chantier;
            view.SectionTextBox.Text = currentEngagement.Section;
            view.NatureTextBox.Text = currentEngagement.Nature;
            view.ComposantsTextBox.Text = currentEngagement.Composants;
            view.CompteGeneralTextBox.Text = currentEngagement.CompteGeneral;

            view.MontantHTVATextBox.Text = currentEngagement.TotalHTva.ToString("F2");
            view.MontantTVATextBox.Text = currentEngagement.TotalTva.ToString("F2");
            view.MontantTTCTextBox.Text = currentEngagement.TotalTtc.ToString("F2");
            view.CautionnementTextBox.Text = currentEngagement.Caution.ToString("F2");

            view.DebutExecutionDatePicker.SelectedDate = currentEngagement.DateDebutExecution;
            view.DelaiExecutionTextBox.Text = currentEngagement.DelaiExecution.ToString();
            view.TypeDelaiTextBox.Text = currentEngagement.TypeDelaiExecution;

            view.DTMETTextBox.Text = currentEngagement.DtMet;
            view.CSCTextBox.Text = currentEngagement.Csc;
            view.NotesTextBox.Text = currentEngagement.Notes;
        }

        private void UpdateEngagementFromView()
        {
            currentEngagement.Annee = int.Parse(view.AnneeTextBox.Text);
            currentEngagement.NumeroSequence = int.Parse(view.NumeroTextBox.Text);
            currentEngagement.Indice = view.IndiceTextBox.Text;
            currentEngagement.Type = view.TypeComboBox.SelectedIndex;
            currentEngagement.Statut = view.StatutComboBox.SelectedIndex;
            currentEngagement.Date = view.DatePicker.SelectedDate ?? DateTime.Now;
            currentEngagement.Origine = view.OrigineComboBox.SelectedIndex;
            currentEngagement.Principal = view.PrincipalTextBox.Text;
            currentEngagement.AdjudicataireId = view.AdjudicataireIdTextBox.Text;
            currentEngagement.AdjudicataireNom = view.AdjudicataireNomTextBox.Text;

            currentEngagement.Chantier = view.ChantierTextBox.Text;
            currentEngagement.Section = view.SectionTextBox.Text;
            currentEngagement.Nature = view.NatureTextBox.Text;
            currentEngagement.Composants = view.ComposantsTextBox.Text;
            currentEngagement.CompteGeneral = view.CompteGeneralTextBox.Text;

            decimal.TryParse(view.MontantHTVATextBox.Text, out decimal htva);
            currentEngagement.TotalHTva = htva;
            decimal.TryParse(view.MontantTVATextBox.Text, out decimal tva);
            currentEngagement.TotalTva = tva;
            decimal.TryParse(view.CautionnementTextBox.Text, out decimal caution);
            currentEngagement.Caution = caution;

            currentEngagement.DateDebutExecution = view.DebutExecutionDatePicker.SelectedDate;
            int.TryParse(view.DelaiExecutionTextBox.Text, out int delai);
            currentEngagement.DelaiExecution = delai;
            currentEngagement.TypeDelaiExecution = view.TypeDelaiTextBox.Text;

            currentEngagement.DtMet = view.DTMETTextBox.Text;
            currentEngagement.Csc = view.CSCTextBox.Text;
            currentEngagement.Notes = view.NotesTextBox.Text;
        }

        private void UpdateViewState()
        {
            var isViewMode = editMode == EditMode.View;
            var hasRecords = engagements?.Any() ?? false;

            // Boutons de navigation
            view.FirstButton.IsEnabled = isViewMode && hasRecords;
            view.PreviousButton.IsEnabled = isViewMode && hasRecords && currentIndex > 0;
            view.NextButton.IsEnabled = isViewMode && hasRecords && currentIndex < engagements.Count - 1;
            view.LastButton.IsEnabled = isViewMode && hasRecords;

            // Boutons d'action
            view.AddButton.IsEnabled = isViewMode;
            //view.EditButton.IsEnabled = isViewMode && currentEngagement != null;
            view.DeleteButton.IsEnabled = isViewMode && currentEngagement != null;
            view.SaveButton.IsEnabled = !isViewMode;
            view.CancelButton.IsEnabled = !isViewMode;
            view.SearchButton.IsEnabled = isViewMode;

            // Champs
            SetFieldsReadOnly(isViewMode);

            // Texte du mode
            view.ModeTextBlock.Text = editMode switch
            {
                EditMode.View => "Consultation",
                EditMode.Edit => "Modification",
                EditMode.Add => "Ajout",
                _ => ""
            };
        }

        private void SetFieldsReadOnly(bool isReadOnly)
        {
            view.AnneeTextBox.IsReadOnly = isReadOnly;
            view.NumeroTextBox.IsReadOnly = isReadOnly;
            view.IndiceTextBox.IsReadOnly = isReadOnly;
            view.TypeComboBox.IsEnabled = !isReadOnly;
            view.StatutComboBox.IsEnabled = !isReadOnly;
            view.DatePicker.IsEnabled = !isReadOnly;
            view.OrigineComboBox.IsEnabled = !isReadOnly;
            view.PrincipalTextBox.IsReadOnly = isReadOnly;
            view.AdjudicataireIdTextBox.IsReadOnly = isReadOnly;

            view.ChantierTextBox.IsReadOnly = isReadOnly;
            view.SectionTextBox.IsReadOnly = isReadOnly;
            view.NatureTextBox.IsReadOnly = isReadOnly;
            view.ComposantsTextBox.IsReadOnly = isReadOnly;
            view.CompteGeneralTextBox.IsReadOnly = isReadOnly;

            view.MontantHTVATextBox.IsReadOnly = isReadOnly;
            view.MontantTVATextBox.IsReadOnly = isReadOnly;
            view.CautionnementTextBox.IsReadOnly = isReadOnly;

            view.DebutExecutionDatePicker.IsEnabled = !isReadOnly;
            view.DelaiExecutionTextBox.IsReadOnly = isReadOnly;
            view.TypeDelaiTextBox.IsReadOnly = isReadOnly;

            view.DTMETTextBox.IsReadOnly = isReadOnly;
            view.CSCTextBox.IsReadOnly = isReadOnly;
            view.NotesTextBox.IsReadOnly = isReadOnly;

            // Toujours en lecture seule
            view.AdjudicataireNomTextBox.IsReadOnly = true;
            view.MontantTTCTextBox.IsReadOnly = true;
        }

        private void UpdateTotalTTC()
        {
            if (decimal.TryParse(view.MontantHTVATextBox.Text, out decimal htva) &&
                decimal.TryParse(view.MontantTVATextBox.Text, out decimal tva))
            {
                view.MontantTTCTextBox.Text = (htva + tva).ToString("F2");
            }
        }

        private void UpdateRecordCounter()
        {
            view.RecordCountTextBlock.Text = $"{currentIndex + 1} / {engagements.Count}";
        }

        private int GetNextEngagementNumber(int year)
        {
            var maxNumber = engagements
                .Where(e => e.Annee == year)
                .Select(e => e.NumeroSequence)
                .DefaultIfEmpty(0)
                .Max();

            return maxNumber + 1;
        }

        private Engagement MapRowToEngagement(System.Data.DataRow row)
        {
            return new Engagement
            {
                Numero = row["ENG_NUMERO"].ToString(),
                Annee = Convert.ToInt32(row["ENG_NUMERO"].ToString().Substring(0, 4)),
                NumeroSequence = Convert.ToInt32(row["ENG_NUMERO"].ToString().Substring(4, 4)),
                Indice = row["ENG_NUMERO"].ToString().Length > 8 ? row["ENG_NUMERO"].ToString().Substring(8, 1) : " ",
                Type = Convert.ToInt32(row["ENG_TYPE"]),
                Date = Convert.ToDateTime(row["ENG_DATE"]),
                Origine = Convert.ToInt32(row["ENG_ORIGINE"]),
                AdjudicataireId = row["ENG_ADJID"].ToString(),
                AdjudicataireNom = row["ENG_ADJNOM"].ToString(),
                Principal = row["ENG_PRINCIPAL"].ToString(),
                Chantier = row["ENG_CHANTIER"].ToString(),
                Section = row["ENG_SECTION"].ToString(),
                Nature = row["ENG_NATURE"].ToString(),
                Composants = row["ENG_COMPOSANTS"].ToString(),
                DtMet = row["ENG_DTMET"].ToString(),
                Csc = row["ENG_CSC"].ToString(),
                TotalHTva = Convert.ToDecimal(row["ENG_TOTHTVA"]),
                TotalTva = Convert.ToDecimal(row["ENG_TOTTVA"]),
                TotalTtc = Convert.ToDecimal(row["ENG_TOTTTC"]),
                Caution = Convert.ToDecimal(row["ENG_CAUTION"]),
                CompteGeneral = row["ENG_CPTGEN"].ToString(),
                DateDebutExecution = row["ENG_DEBUTEXEC"] == DBNull.Value ? null : (DateTime?)row["ENG_DEBUTEXEC"],
                DelaiExecution = Convert.ToInt32(row["ENG_DELAIEXEC"]),
                TypeDelaiExecution = row["ENG_TYPEDELAIEXEC"].ToString(),
                Statut = Convert.ToInt32(row["ENG_STATUT"]),
                Notes = row["ENG_NOTES"].ToString(),
                IdActivite = Convert.ToInt32(row["IDACTIVITE"])
            };
        }

        #region Database Operations

        private async Task InsertEngagement()
        {
            var query = @"
                INSERT INTO Engagements (
                    ENG_NUMERO, ENG_TYPE, ENG_DATE, ENG_ORIGINE,
                    ENG_ADJID, ENG_ADJNOM, ENG_PRINCIPAL,
                    ENG_CHANTIER, ENG_SECTION, ENG_NATURE, ENG_COMPOSANTS,
                    ENG_DTMET, ENG_CSC, ENG_TOTHTVA, ENG_TOTTVA, ENG_TOTTTC,
                    ENG_CAUTION, ENG_CPTGEN, ENG_DEBUTEXEC, ENG_DELAIEXEC,
                    ENG_TYPEDELAIEXEC, ENG_STATUT, ENG_NOTES, IDACTIVITE,
                    ENG_LASTNUMFAC
                ) VALUES (
                    @numero, @type, @date, @origine,
                    @adjId, @adjNom, @principal,
                    @chantier, @section, @nature, @composants,
                    @dtMet, @csc, @totalHTva, @totalTva, @totalTtc,
                    @caution, @cpteGen, @debutExec, @delaiExec,
                    @typeDelaiExec, @statut, @notes, @idActivite, 0
                )";

            var parameters = GetEngagementParameters();
            await AdsDao.ExecuteNonQueryAsync(query, parameters);

            // Mise à jour de la table des indices
            await UpdateNextNumber(currentEngagement.Numero);
        }

        private async Task UpdateEngagement()
        {
            var query = @"
                UPDATE Engagements SET
                    ENG_TYPE = @type,
                    ENG_DATE = @date,
                    ENG_ORIGINE = @origine,
                    ENG_ADJID = @adjId,
                    ENG_ADJNOM = @adjNom,
                    ENG_PRINCIPAL = @principal,
                    ENG_CHANTIER = @chantier,
                    ENG_SECTION = @section,
                    ENG_NATURE = @nature,
                    ENG_COMPOSANTS = @composants,
                    ENG_DTMET = @dtMet,
                    ENG_CSC = @csc,
                    ENG_TOTHTVA = @totalHTva,
                    ENG_TOTTVA = @totalTva,
                    ENG_TOTTTC = @totalTtc,
                    ENG_CAUTION = @caution,
                    ENG_CPTGEN = @cpteGen,
                    ENG_DEBUTEXEC = @debutExec,
                    ENG_DELAIEXEC = @delaiExec,
                    ENG_TYPEDELAIEXEC = @typeDelaiExec,
                    ENG_STATUT = @statut,
                    ENG_NOTES = @notes,
                    IDACTIVITE = @idActivite
                WHERE ENG_NUMERO = @numero";

            var parameters = GetEngagementParameters();
            await AdsDao.ExecuteNonQueryAsync(query, parameters);
        }

        private async Task DeleteEngagement()
        {
            var query = "DELETE FROM Engagements WHERE ENG_NUMERO = @numero";
            var parameters = new Dictionary<string, object>
            {
                { "@numero", currentEngagement.Numero }
            };
            await AdsDao.ExecuteNonQueryAsync(query, parameters);
        }

        private async Task<bool> HasFactures(string numeroEngagement)
        {
            var query = "SELECT COUNT(*) FROM Factures WHERE FAC_ENGAGEMENT = @numero";
            var parameters = new Dictionary<string, object>
            {
                { "@numero", numeroEngagement }
            };

            var result = await AdsDao.ExecuteScalarAsync(query, parameters);
            return Convert.ToInt32(result) > 0;
        }

        private async Task UpdateNextNumber(string numero)
        {
            var query = @"
                UPDATE Indices 
                SET VALEUR = @numero 
                WHERE TYPE = 'ENG' AND VALEUR < @numero";

            var parameters = new Dictionary<string, object>
            {
                { "@numero", numero }
            };

            await AdsDao.ExecuteNonQueryAsync(query, parameters);
        }

        private Dictionary<string, object> GetEngagementParameters()
        {
            return new Dictionary<string, object>
            {
                { "@numero", currentEngagement.Numero },
                { "@type", currentEngagement.Type },
                { "@date", currentEngagement.Date },
                { "@origine", currentEngagement.Origine },
                { "@adjId", currentEngagement.AdjudicataireId ?? "" },
                { "@adjNom", currentEngagement.AdjudicataireNom ?? "" },
                { "@principal", currentEngagement.Principal ?? "" },
                { "@chantier", currentEngagement.Chantier ?? "" },
                { "@section", currentEngagement.Section ?? "" },
                { "@nature", currentEngagement.Nature ?? "" },
                { "@composants", currentEngagement.Composants ?? "" },
                { "@dtMet", currentEngagement.DtMet ?? "" },
                { "@csc", currentEngagement.Csc ?? "" },
                { "@totalHTva", currentEngagement.TotalHTva },
                { "@totalTva", currentEngagement.TotalTva },
                { "@totalTtc", currentEngagement.TotalTtc },
                { "@caution", currentEngagement.Caution },
                { "@cpteGen", currentEngagement.CompteGeneral ?? "" },
                { "@debutExec", currentEngagement.DateDebutExecution ?? (object)DBNull.Value },
                { "@delaiExec", currentEngagement.DelaiExecution },
                { "@typeDelaiExec", currentEngagement.TypeDelaiExecution ?? "" },
                { "@statut", currentEngagement.Statut },
                { "@notes", currentEngagement.Notes ?? "" },
                { "@idActivite", currentEngagement.IdActivite }
            };
        }

        #endregion
    }
}