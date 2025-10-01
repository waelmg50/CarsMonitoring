using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Locations.Models
{
    public class Car : BaseEntity
    {
        public string CardNo { get; set; } = string.Empty;
        public string ProjectName { get; set; }
        public string CarNo { get; set; }
        public string ExecutingCompany { get; set; }
        public string TransportContractor { get; set; }
        public string DriverName { get; set; }
        public int? PayLoad { get; set; }
        public string CarColor { get; set; }
        public DateTime? ContractBeginDate { get; set; }
        public DateTime? ContractEndDate { get; set; }
        public string CarImage { get; set; }
    }
}
