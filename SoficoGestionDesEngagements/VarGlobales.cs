using D4L.Bob;
using D4L.Bob.Entities.Common;
using D4L.Bob.Entities.Folder;
using SoficoGestionDesEngagements.Models;

namespace SoficoGestionDesEngagements
{
    public static class VarGlobales
    {
        public static Folders Bob50Folder { get; set; }

        public static bool Bob50ConnectionOk { get; set; }

        public static Config Bob50Config { get; set; }

        public static UserAd activeUserAd { get; set; }
    }
}