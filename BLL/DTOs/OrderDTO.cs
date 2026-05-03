using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.DTOs
{
    public class OrderDTO
    {
        public int Id { get; set; }
        public int TableId { get; set; }
        public int MenuItemId { get; set; }
        public int Quantity { get; set; }
    }
}




