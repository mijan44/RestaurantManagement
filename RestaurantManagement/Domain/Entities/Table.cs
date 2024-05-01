using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Table
    {
        public int TableId { get; set; }
        public int TableCode { get; set; }
        public string TableName { get; set; }
        public int Active { get; set; }

    }
}
