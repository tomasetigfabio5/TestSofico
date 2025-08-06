using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SoficoGestionDesEngagements.Models
{
    public class Engagement : INotifyPropertyChanged
    {
        private string _numero;
        private int _annee;
        private int _numeroSequence;
        private string _indice;
        private int _type;
        private DateTime _date;
        private int _origine;
        private string _adjudicataireId;
        private string _adjudicataireNom;
        private string _principal;
        private string _chantier;
        private string _section;
        private string _nature;
        private string _composants;
        private string _dtMet;
        private string _csc;
        private decimal _totalHTva;
        private decimal _totalTva;
        private decimal _totalTtc;
        private decimal _caution;
        private string _compteGeneral;
        private DateTime? _dateDebutExecution;
        private int _delaiExecution;
        private string _typeDelaiExecution;
        private int _statut;
        private string _notes;
        private int _idActivite;

        public string Numero
        {
            get => _numero;
            set { _numero = value; OnPropertyChanged(); }
        }

        public int Annee
        {
            get => _annee;
            set { _annee = value; OnPropertyChanged(); UpdateNumero(); }
        }

        public int NumeroSequence
        {
            get => _numeroSequence;
            set { _numeroSequence = value; OnPropertyChanged(); UpdateNumero(); }
        }

        public string Indice
        {
            get => _indice;
            set { _indice = value; OnPropertyChanged(); UpdateNumero(); }
        }

        public int Type
        {
            get => _type;
            set { _type = value; OnPropertyChanged(); }
        }

        public DateTime Date
        {
            get => _date;
            set { _date = value; OnPropertyChanged(); }
        }

        public int Origine
        {
            get => _origine;
            set { _origine = value; OnPropertyChanged(); }
        }

        public string AdjudicataireId
        {
            get => _adjudicataireId;
            set { _adjudicataireId = value; OnPropertyChanged(); }
        }

        public string AdjudicataireNom
        {
            get => _adjudicataireNom;
            set { _adjudicataireNom = value; OnPropertyChanged(); }
        }

        public string Principal
        {
            get => _principal;
            set { _principal = value; OnPropertyChanged(); }
        }

        public string Chantier
        {
            get => _chantier;
            set { _chantier = value; OnPropertyChanged(); }
        }

        public string Section
        {
            get => _section;
            set { _section = value; OnPropertyChanged(); }
        }

        public string Nature
        {
            get => _nature;
            set { _nature = value; OnPropertyChanged(); }
        }

        public string Composants
        {
            get => _composants;
            set { _composants = value; OnPropertyChanged(); }
        }

        public string DtMet
        {
            get => _dtMet;
            set { _dtMet = value; OnPropertyChanged(); }
        }

        public string Csc
        {
            get => _csc;
            set { _csc = value; OnPropertyChanged(); }
        }

        public decimal TotalHTva
        {
            get => _totalHTva;
            set { _totalHTva = value; OnPropertyChanged(); UpdateTotalTtc(); }
        }

        public decimal TotalTva
        {
            get => _totalTva;
            set { _totalTva = value; OnPropertyChanged(); UpdateTotalTtc(); }
        }

        public decimal TotalTtc
        {
            get => _totalTtc;
            set { _totalTtc = value; OnPropertyChanged(); }
        }

        public decimal Caution
        {
            get => _caution;
            set { _caution = value; OnPropertyChanged(); }
        }

        public string CompteGeneral
        {
            get => _compteGeneral;
            set { _compteGeneral = value; OnPropertyChanged(); }
        }

        public DateTime? DateDebutExecution
        {
            get => _dateDebutExecution;
            set { _dateDebutExecution = value; OnPropertyChanged(); }
        }

        public int DelaiExecution
        {
            get => _delaiExecution;
            set { _delaiExecution = value; OnPropertyChanged(); }
        }

        public string TypeDelaiExecution
        {
            get => _typeDelaiExecution;
            set { _typeDelaiExecution = value; OnPropertyChanged(); }
        }

        public int Statut
        {
            get => _statut;
            set { _statut = value; OnPropertyChanged(); }
        }

        public string Notes
        {
            get => _notes;
            set { _notes = value; OnPropertyChanged(); }
        }

        public int IdActivite
        {
            get => _idActivite;
            set { _idActivite = value; OnPropertyChanged(); }
        }

        private void UpdateNumero()
        {
            Numero = $"{Annee:0000}{NumeroSequence:0000}{(string.IsNullOrWhiteSpace(Indice) ? " " : Indice)}";
        }

        private void UpdateTotalTtc()
        {
            TotalTtc = TotalHTva + TotalTva;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
