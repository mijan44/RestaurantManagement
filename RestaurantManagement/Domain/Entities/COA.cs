using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class COA
    {
        public int COAID { get; set; }
        public string COACode { get; set; }
        public string? COAName { get; set; }
        public bool Active { get; set; }
        public string AccountType { get; set; }
        public int? ParentId { get; set; }
    }
}
