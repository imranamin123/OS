using DTO;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class CountryDb
    {
        public OSDBContext db;

        public CountryDb()
        {
            db = new OSDBContext();
        }

        public IEnumerable<Country> GetAll()
        {
            return db.Countries.ToList();
        }
        public Country GetById(long Id)
        {
            return db.Countries.Find(Id);
        }
        
        public void Inser(Country country)
        {
            db.Countries.Add(country);
            Save();
        }

        public void Delete(long Id)
        {
            Country country = db.Countries.Find(Id);
            db.Countries.Remove(country);
            Save();
        }

        public void Update(Country country)
        {
            db.Entry(country).State = EntityState.Modified;
            Save();
        }

        public void Save()
        {
            db.SaveChanges();
        }
    }
}
