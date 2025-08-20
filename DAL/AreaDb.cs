using DTO;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Data.Entity.Migrations;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class AreaDb
    {
        public OSDBContext db;

        public AreaDb()
        {
            db = new OSDBContext();
        }

        public IEnumerable<Area> GetAll()
        {
            return db.Areas.ToList();
        }
        public Area GetById(long Id)
        {
            return db.Areas.Find(Id);
        }

        public void Inser(Area Area)
        {
            db.Areas.Add(Area);
            Save();
        }

        public void Delete(long Id)
        {
            Area Area = db.Areas.Find(Id);
            db.Areas.Remove(Area);
            Save();
        }

        public void Update(Area Area)
        {
            db.Entry(Area).State = EntityState.Modified;
            Save();
        }

        public void Save()
        {
            db.SaveChanges();
        }
    }
}
