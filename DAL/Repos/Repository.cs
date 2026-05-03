using DAL.EF;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace DAL.Repos
{
    public class Repository<T> where T : class
    {
           DbSet<T> table;
           RestaurantContext db;

        public Repository(RestaurantContext db)
        {
            this.db = db;
            table = db.Set<T>();
        }

        public List<T> Get()
        {
            return table.ToList();
        }

        public T Get(int id)
        {
            return table.Find(id)!;
        }

        public bool Create(T obj)
        {
            table.Add(obj);
            return db.SaveChanges() > 0;
        }


        public bool Delete(int id)
        {
            var ex = table.Find(id);
            if (ex == null) return false;

            table.Remove(ex);
            return db.SaveChanges() > 0;
        }
    }
}
