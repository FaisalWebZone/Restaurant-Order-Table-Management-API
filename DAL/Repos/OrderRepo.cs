using DAL.EF;
using DAL.EF.Models;
using DAL.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace DAL.Repos
{
    internal class OrderRepo : IRepository<Order>, IOrderFeature
    {
         RestaurantContext db;

        public OrderRepo(RestaurantContext db)
        {
            this.db = db;
        }

        public bool Create(Order obj)
        {
            db.Orders.Add(obj);
            return db.SaveChanges() > 0;
        }

        public List<Order> Get()
        {
            return db.Orders
                     .Include(o => o.Table)
                     .Include(o => o.MenuItem)
                     .ToList();
        }

        public Order Get(int id)
        {
            var order = db.Orders
                          .Include(o => o.Table)
                          .Include(o => o.MenuItem)
                          .SingleOrDefault(o => o.Id == id);

            return order!;
        }

        public bool Update(Order obj)
        {
            var ex = db.Orders.Find(obj.Id);
            if (ex == null) return false;

            db.Entry(ex).CurrentValues.SetValues(obj);
            return db.SaveChanges() > 0;
        }

        public bool Delete(int id)
        {
            var ex = db.Orders.Find(id);
            if (ex == null) return false;

            db.Orders.Remove(ex);
            return db.SaveChanges() > 0;
        }


        public List<Order> GetOrdersByTable(int tableId)
        {
            return db.Orders
                     .Include(o => o.MenuItem)
                     .Where(o => o.TableId == tableId)
                     .ToList();
        }

        public List<Order> GetOrdersByMenuItem(int menuItemId)
        {
            return db.Orders
                     .Include(o => o.Table)
                     .Where(o => o.MenuItemId == menuItemId)
                     .ToList();
        }

        public decimal TotalBilling()
        {
            return db.Orders
                     .Include(o => o.MenuItem)
                     .Sum(o => o.Quantity * o.MenuItem.Price);
        }

        public MenuItem? MostOrderedMenuItem()
        {
            var result = db.Orders
                           .GroupBy(o => o.MenuItemId)
                           .Select(g => new
                           {
                               MenuItemId = g.Key,
                               TotalQty = g.Sum(x => x.Quantity)
                           })
                           .OrderByDescending(x => x.TotalQty)
                           .FirstOrDefault();

            if (result == null) return null;

            return db.MenuItems.Find(result.MenuItemId);
        }

        public Table? TableWithMostOrders()
        {
            var result = db.Orders
                           .GroupBy(o => o.TableId)
                           .Select(g => new
                           {
                               TableId = g.Key,
                               TotalOrders = g.Count()
                           })
                           .OrderByDescending(x => x.TotalOrders)
                           .FirstOrDefault();

            if (result == null) return null;

            return db.Tables.Find(result.TableId);
        }
    }
}
