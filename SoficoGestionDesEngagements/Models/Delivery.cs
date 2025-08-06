using D4L.Bob.Entities.Common;
using D4L.Bob.Entities.Folder;
using MathNet.Numerics.Differentiation;
using NPOI.SS.Formula.Functions;
using System.Windows.Media;

namespace SoficoGestionDesEngagements.Models;

public class Delivery
{
    public string Company { get; set; }
    public string Customer { get; set; }
    public string Refbob { get; set; }
    public string Products { get; set; }
    public Int64 Numcmde { get; set; }
    public string Contrat { get; set; }
    public string Shiptype { get; set; }
    public DateTime LoadingDate { get; set; }
    public double LoadWght { get; set; }
    public double Pcibase { get; set; }
    public double Pcimin { get; set; }
    public double Pcimax { get; set; }
    public double Pcicalc { get; set; }
    public string Refcmd { get; set; }
    public string Cltcmd { get; set; }
    public double Prxcmd { get; set; }
    public string Devise { get; set; }
    public string Incoterm { get; set; }
    public string Cdtcmd { get; set; }
    public string Commentaire1 { get; set; }
    public string Commentaire2 { get; set; }
    public string Type { get; set; }
    public string Typefact { get; set; }
    public bool Qurecep { get; set; }
    public double Prixbase { get; set; }
    public string Lplfct { get; set; }
    public string Dstfct { get; set; }
    public string Livfct { get; set; }
    public double Logfct { get; set; }
    public string Ldvfct { get; set; }
    public bool TRecep { get; set; }
    public Compan InvoiceCustomer { get; set; }
    public Compan VatInvoiceCustomer { get; set; }
}