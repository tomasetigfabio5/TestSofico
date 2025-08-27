using D4L.ADS.Dao;
using D4L.Bob.Repositories;
using D4L.Bob.Services;
using Microsoft.AspNetCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SoficoGestionDesEngagements.AppSettings;
using SoficoGestionDesEngagements.GUI;
using SoficoGestionDesEngagements.Models;
using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.DirectoryServices.AccountManagement;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;


namespace SoficoGestionDesEngagements.Controllers
{

    public class ConnectController
    {
        public event EventHandler<string> ViewChangeRequest;

        private readonly ILogger<HomeController> logger;
        private readonly AppOptions appOptions;
        private readonly IAdsDao AdsDao;
        private readonly IBobService BobService;
        private readonly IBobRepository BobRepository;

        public List<UserAd> listUsers { get; set; }

        ConnectView? _connectView;

        public ConnectController(IOptions<AppOptions> appOptions, ILogger<HomeController> logger, IAdsDao adsDao, IBobService bobService, IBobRepository bobRepository)
        {
            this.appOptions = appOptions.Value;
            this.logger = logger;
            this.AdsDao = adsDao;
            this.BobService = bobService;
            this.BobRepository = bobRepository;
        }


        public void GetView(ConnectView h)
        {
            this._connectView = h;
            listUsers = GetGroupUsersWithAccountManagement();
            h.UserComboBox.ItemsSource = listUsers;
            h.UserComboBox.SelectedIndex = 2;

            h.PasswordBox.Password = "Fargbi.123/*-";

            h.CompanyComboBox.Items.Add(VarGlobales.Bob50Folder.Id);
            h.CompanyComboBox.SelectedIndex = 0;
            h.CompanyName.Text = VarGlobales.Bob50Folder.Name;
        }


        /// <summary>
        /// Récupère la liste des utilisateurs d'un groupe AD en utilisant AccountManagement (recommandé)
        /// </summary>
        /// <param name="groupName">Nom du groupe AD</param>
        /// <returns>Liste des utilisateurs du groupe</returns>
        public List<UserAd> GetGroupUsersWithAccountManagement()
        {
            var users = new List<UserAd>();

            try
            {
                using (var context = new PrincipalContext(ContextType.Domain, appOptions.AdDomain))
                {
                    // Rechercher le groupe
                    using (var group = GroupPrincipal.FindByIdentity(context, appOptions.AdGroupName))
                    {
                        if (group == null)
                        {
                            throw new ArgumentException($"Groupe '{appOptions.AdGroupName}' non trouvé");
                        }

                        // Récupérer les membres du groupe
                        foreach (var member in group.GetMembers())
                        {
                            if (member is UserPrincipal user)
                            {
                                users.Add(new UserAd
                                {
                                    Username = user.SamAccountName,
                                    DisplayName = user.DisplayName,
                                    Email = user.EmailAddress,
                                    FirstName = user.GivenName,
                                    LastName = user.Surname,
                                    IsEnabled = user.Enabled ?? false,
                                    DistinguishedName = user.DistinguishedName
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la récupération des utilisateurs : {ex.Message}");
                throw;
            }

            return users;
        }


        public void ConnectClick()
        {

            string selectedUser = ((UserAd)_connectView.UserComboBox.SelectedItem).Username;
            var password = _connectView.PasswordBox.Password;

            if (string.IsNullOrEmpty(selectedUser) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Veuillez sélectionner un utilisateur et saisir le mot de passe.");
                return;
            }

            try
            {
                using (PrincipalContext context = new PrincipalContext(ContextType.Domain))
                {
                    bool isValid = context.ValidateCredentials(selectedUser, password);
                    if (isValid)
                    {
                        VarGlobales.activeUserAd = (UserAd)_connectView.UserComboBox.SelectedItem;
                        _connectView.UserComboBox.IsEnabled = false;
                        _connectView.PasswordBox.IsEnabled = false;
                        _connectView.buttonConnect.Visibility = Visibility.Collapsed;

                        MessageBox.Show($"Bienvenue {((UserAd)_connectView.UserComboBox.SelectedItem).DisplayName} !");

                        ViewChangeRequest.Invoke(this, "Home");
                    }
                    else
                    {
                        MessageBox.Show("Authentification échouée. Vérifiez vos identifiants.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur d'authentification : {ex.Message}");
            }
        }
    }
}
