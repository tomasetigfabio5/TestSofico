using D4L.Bob.Entities.Common;
using D4L.Bob.Entities.Folder;
using MathNet.Numerics.Differentiation;
using NPOI.SS.Formula.Functions;
using System.Windows.Media;

namespace SoficoGestionDesEngagements.Models;

public class ColumnDefinition
{
    public string PropertyName { get; set; }
    public string Title { get; set; }
    public double Width { get; set; }

    public ColumnDefinition(string propertyName, string title, double width)
    {
        PropertyName = propertyName;
        Title = title;
        Width = width;
    }

}
