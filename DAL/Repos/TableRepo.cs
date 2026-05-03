using DAL.EF;
using DAL.EF.Models;
using DAL.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class TableRepo : IRepository<Table>
    {
        RestaurantContext db;
        public TableRepo(RestaurantContext db)
        {
            this.db = db;
        }

        public bool Create(Table obj)
        {
            db.Tables.Add(obj);
            return db.SaveChanges() > 0;
        }

        public List<Table> Get()
        {
            return db.Tables.ToList();
        }

        public Table Get(int id)
        {
            return db.Tables.Find(id);
        }

        public bool Update(Table obj)
        {
            var ex = db.Tables.Find(obj.Id);
            db.Entry(ex).CurrentValues.SetValues(obj);
            return db.SaveChanges() > 0;
        }

        public bool Delete(int id)
        {
            var ex = db.Tables.Find(id);
            db.Tables.Remove(ex);
            return db.SaveChanges() > 0;
        }
    }
}
