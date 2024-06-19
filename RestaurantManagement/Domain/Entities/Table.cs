using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;


namespace Domain.Entities
{
    public class Table
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int TableId { get; set; }
        public string TableCode { get; set; }
        public string TableName { get; set; }
        public bool Active { get; set; } = false;

    }
}
