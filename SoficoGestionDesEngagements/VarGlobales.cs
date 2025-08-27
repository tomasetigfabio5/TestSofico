using D4L.Bob;
using D4L.Bob.Entities.Common;
using D4L.Bob.Entities.Folder;
using SoficoGestionDesEngagements.Models;

namespace SoficoGestionDesEngagements
{
    public static class VarGlobales
    {
        public static Folders Bob50Folder = new Folders();
        public static bool Bob50ConnectionOk { get; set; }
     
        public static Config Bob50Config = new Config();    

        public static List<UserAd> listUsersAd = new List<UserAd>();
        public static UserAd activeUserAd { get; set; }

        public static List<Compan> listCustomers = new List<Compan>();
        public static List<Compan> listSuppliers = new List<Compan>();
        public static object searchResult { get; set;}

    }
}