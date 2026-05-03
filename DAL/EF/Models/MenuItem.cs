using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.EF.Models
{
    public class MenuItem
    {
        [Key]
        public int Id { get; set; }

        [Column(TypeName = "VARCHAR")]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public virtual List<Order> Orders { get; set; }

        public MenuItem()
        {
            Orders = new List<Order>();
        }
    }
}
