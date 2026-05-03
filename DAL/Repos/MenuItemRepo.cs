using DAL.EF;
using DAL.EF.Models;
using DAL.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DAL.Repos
{
    internal class MenuItemRepo : IRepository<MenuItem>
    {
         RestaurantContext db;
        public MenuItemRepo(RestaurantContext db)
        {
            this.db = db;
        }

        public bool Create(MenuItem obj)
        {
            db.MenuItems.Add(obj);
            return db.SaveChanges() > 0;
        }

        public List<MenuItem> Get()
        {
            return db.MenuItems.ToList();
        }

        public MenuItem? Get(int id)
        {
            return db.MenuItems.Find(id);
        }

        public bool Update(MenuItem obj)
        {
            var ex = db.MenuItems.Find(obj.Id);
            if (ex == null) return false; 
            db.Entry(ex).CurrentValues.SetValues(obj);
            return db.SaveChanges() > 0;
        }

        public bool Delete(int id)
        {
            var ex = db.MenuItems.Find(id);
            if (ex == null) return false;
            db.MenuItems.Remove(ex);
            return db.SaveChanges() > 0;
        }
    }
}
