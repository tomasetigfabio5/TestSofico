using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace SoficoGestionDesEngagements.Models
{
    public class LicenseData
    {
        public string? SoftwareName { get; set; }
        public string? Version { get; set; }
        public string? Customer { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime UntilDate { get; set; }
        public string? Hash { get; set; }

        public List<KeyValue_D4L> ToKeyValueList()
        {
            return new List<KeyValue_D4L>
            {
                new KeyValue_D4L { Key = "Software Name", Value = SoftwareName ?? string.Empty },
                new KeyValue_D4L { Key = "Version", Value = Version ?? string.Empty},
                new KeyValue_D4L { Key = "Customer", Value = Customer ?? string.Empty },
                new KeyValue_D4L { Key = "Start Date", Value = FromDate.ToString("dd/MM/yyyy") },
                new KeyValue_D4L { Key = "End Date", Value = UntilDate.ToString("dd/MM/yyyy") },
                new KeyValue_D4L { Key = "Hash", Value = Hash ?? string.Empty }
            };

        }
    }

}
