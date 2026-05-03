using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.EF.Models
{
    public class Table
    {
        [Key]
        public int Id { get; set; }

        [Column(TypeName = "VARCHAR")]
        [StringLength(20)]
        public string Name { get; set; } = string.Empty;

        public int Seat { get; set; }

        public virtual List<Order> Orders { get; set; }

        public Table()
        {
            Orders = new List<Order>();
        }
    }
}
