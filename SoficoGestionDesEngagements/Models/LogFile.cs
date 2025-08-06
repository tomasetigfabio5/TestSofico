using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoficoGestionDesEngagements.Models
{
    public class LogFile
    {
        public string Name { get; set; }
        public bool IsSelected { get; set; }
        public DateTime LastModified { get; set; }
    }
}
