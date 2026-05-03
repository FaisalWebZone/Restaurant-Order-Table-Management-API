using DAL.EF.Models;
using System.Collections.Generic;

namespace DAL.Interfaces
{
    public interface IOrderFeature
    {
        List<Order> GetOrdersByTable(int tableId);
        List<Order> GetOrdersByMenuItem(int menuItemId);

        decimal TotalBilling();
        MenuItem? MostOrderedMenuItem();
        Table? TableWithMostOrders();
    }
}
