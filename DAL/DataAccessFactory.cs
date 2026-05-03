using DAL.EF;
using DAL.EF.Models;
using DAL.Interfaces;
using DAL.Repos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DataAccessFactory
    {
        RestaurantContext db;
        public DataAccessFactory(RestaurantContext db)
        {
            this.db = db;
        }

        public IRepository<Table> TableData()
        {
            return new TableRepo(db);
        }

        public IRepository<MenuItem> MenuItemData()
        {
            return new MenuItemRepo(db);
        }

        public IRepository<Order> OrderData()
        {
            return new OrderRepo(db);
        }

        public IOrderFeature OrderFeature()
        {
            return new OrderRepo(db);
        }
    }
}
