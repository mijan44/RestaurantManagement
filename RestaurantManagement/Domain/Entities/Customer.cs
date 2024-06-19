using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Customer
    {
        public int CustomerID { get; set; }
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public bool Active { get; set; }
        public int Age { get; set; }
        public string Contact { get; set; }
        public string? Address { get; set; }
        public string? Email { get; set; }
        public string Gender { get; set; }
        public string? MaritalStaus { get; set; }
        public decimal Credit { get; set; }
    }
} 
