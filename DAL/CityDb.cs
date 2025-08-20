using DTO;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class CityDb
    {
        public OSDBContext db;

        public CityDb()
        {
            db = new OSDBContext();
        }

        public IEnumerable<City> GetAll()
        {
            return db.Cities.ToList();
        }
        public City GetById(long Id)
        {
            return db.Cities.Find(Id);
        }

        public void Inser(City city)
        {
            db.Cities.Add(city);
            Save();
        }

        public void Delete(long Id)
        {
            City city = db.Cities.Find(Id);
            db.Cities.Remove(city);
            Save();
        }

        public void Update(City city)
        {
            db.Entry(city).State = EntityState.Modified;
            Save();
        }

        public void Save()
        {
            db.SaveChanges();
        }
    }
}
