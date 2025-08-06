using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoficoGestionDesEngagements.Models
{
    public class KeyValue_D4L
    {
        public string Key { get; set; }
        public object Value { get; set; }
        public bool IsBoolean()
        {
            return Value is bool;
        }
    }

}
