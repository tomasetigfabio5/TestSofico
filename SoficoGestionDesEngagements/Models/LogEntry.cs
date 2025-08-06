using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoficoGestionDesEngagements.Models
{
    public class LogEntry
    {
        public DateTime Timestamp { get; set; }
        public string LogLevel { get; set; }
        public string ShortMessage { get; set; }
        public string FullMessage { get; set; }
    }
}
