using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDPlusReport.Entity
{
    public class Inventory
    {
        public string? ClientId { get; set; }
        public string? ClientName { get; set; }
        public string? VCollabId { get; set; }
        public string? AccountId { get; set; }
        public string? AccountName { get; set; }
        public DateTime? AccountCreateDate { get; set; }
        public string? AccountActivity { get; set; }
        public string? ProjectId { get; set; }
        public string? ProjectName { get; set; }
        public DateTime? ProjectCreateDate { get; set; }
        public  string? ProjectStatus { get; set; }
        public string? LastWorkLog { get; set; }
    }
}