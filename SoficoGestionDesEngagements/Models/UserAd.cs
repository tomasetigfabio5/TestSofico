using D4L.Bob.Entities.Common;
using D4L.Bob.Entities.Folder;
using MathNet.Numerics.Differentiation;
using NPOI.SS.Formula.Functions;
using System.Windows.Media;

namespace SoficoGestionDesEngagements.Models;

public class UserAd
{

    public string Username { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }
    public string DistinguishedName { get; set; } = string.Empty;

    public override string ToString()
    {
        return $"{DisplayName} ({Username}) - {Email}";
    }
}
