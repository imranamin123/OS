using DTO;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class LocationDb
    {
        public OSDBContext db;

        public LocationDb()
        {
            db = new OSDBContext();
        }

        public IEnumerable<Location> GetAll()
        {
            return db.Locations.ToList();
        }
        public Location GetById(long Id)
        {
            return db.Locations.Find(Id);
        }

        public void Inser(Location Location)
        {
            db.Locations.Add(Location);
            Save();
        }

        public void Delete(long Id)
        {
            Location Location = db.Locations.Find(Id);
            db.Locations.Remove(Location);
            Save();
        }

        public void Update(Location Location)
        {
            db.Entry(Location).State = EntityState.Modified;
            Save();
        }

        public void Save()
        {
            db.SaveChanges();
        }
    }
}
