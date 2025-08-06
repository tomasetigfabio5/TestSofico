using Microsoft.AspNetCore.Authentication;
using SoficoGestionDesEngagements.Controllers;
using SoficoGestionDesEngagements.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace SoficoGestionDesEngagements.GUI
{
    public partial class ADLoginModal : Window
    {
        public ADLoginModal()
        {
            InitializeComponent();
            LoadADUsers();
        }

        private void LoadADUsers()
        {
            try
            {
                string groupName = "NomDuGroupeAD"; // À adapter
                using (PrincipalContext ctx = new PrincipalContext(ContextType.Domain))
                {
                    GroupPrincipal group = GroupPrincipal.FindByIdentity(ctx, groupName);
                    if (group != null)
                    {
                        foreach (Principal p in group.GetMembers())
                        {
                            UserComboBox.Items.Add(p.SamAccountName);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Groupe introuvable.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des utilisateurs : {ex.Message}");
            }
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UserComboBox.SelectedItem?.ToString();
            string password = PasswordBox.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Veuillez sélectionner un utilisateur et saisir le mot de passe.");
                return;
            }

            using (PrincipalContext ctx = new PrincipalContext(ContextType.Domain))
            {
                bool isValid = ctx.ValidateCredentials(username, password);
                if (isValid)
                {
                    MessageBox.Show("Connexion réussie !");
                    this.DialogResult = true;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Échec de l'authentification.");
                }
            }
        }

    }
}
