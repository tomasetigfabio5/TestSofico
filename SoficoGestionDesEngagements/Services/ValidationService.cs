using System;
using System.Collections.Generic;
using System.Linq;
using SoficoGestionDesEngagements.Models;

namespace SoficoGestionDesEngagements.Services
{
    public class ValidationService
    {
        public List<string> ValidateEngagement(Engagement engagement)
        {
            var errors = new List<string>();

            // Validation du numéro
            if (engagement.Annee < 2000 || engagement.Annee > 2099)
                errors.Add("L'année doit être comprise entre 2000 et 2099");

            if (engagement.NumeroSequence < 1 || engagement.NumeroSequence > 9999)
                errors.Add("Le numéro de séquence doit être compris entre 1 et 9999");

            // Validation si statut != En attente
            if (engagement.Statut > 0)
            {
                if (string.IsNullOrWhiteSpace(engagement.AdjudicataireId))
                    errors.Add("L'adjudicataire est obligatoire");

                if (string.IsNullOrWhiteSpace(engagement.Chantier))
                    errors.Add("Le chantier est obligatoire");

                if (string.IsNullOrWhiteSpace(engagement.Section))
                    errors.Add("La section est obligatoire");

                if (string.IsNullOrWhiteSpace(engagement.Nature))
                    errors.Add("La nature est obligatoire");

                if (string.IsNullOrWhiteSpace(engagement.DtMet))
                    errors.Add("La direction territoriale du MET est obligatoire");

                // Vérification du total TTC
                var calculatedTtc = engagement.TotalHTva + engagement.TotalTva;
                if (Math.Abs(engagement.TotalTtc - calculatedTtc) > 0.01m)
                    errors.Add("Le total TTC ne correspond pas à la somme HTVA + TVA");

                // Validation spécifique pour type EXPLOITATION
                if (engagement.Type == 1 && engagement.AdjudicataireId != "ZZZZZZZZZZ")
                    errors.Add("Pour un engagement de type EXPLOITATION, seul le fournisseur fictif [ZZZZZZZZZZ] est autorisé");

                if (engagement.Type != 1 && engagement.AdjudicataireId == "ZZZZZZZZZZ")
                    errors.Add("Le fournisseur fictif [ZZZZZZZZZZ] ne peut être utilisé qu'en mode EXPLOITATION");
            }
            else
            {
                // En mode "En attente", vérifier le compte général
                if (string.IsNullOrWhiteSpace(engagement.CompteGeneral))
                    errors.Add("Le compte général est obligatoire");
            }

            return errors;
        }
    }
}
