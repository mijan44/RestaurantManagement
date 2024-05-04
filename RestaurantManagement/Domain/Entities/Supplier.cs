using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Supplier
    {
        public int SupplierID { get; set; }
        public string SupplierCode { get; set; }
        public string SupplierName { get; set; }
        public string Contact { get; set; }
        public string? Email { get; set; }
        public string Representative { get; set; }
        public bool Active { get; set; }
        public string? Address { get; set; }
        public decimal Credit { get; set; }
    }
}
