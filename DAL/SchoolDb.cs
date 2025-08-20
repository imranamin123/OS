using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using System.Data.Entity;

namespace DAL
{
    public class SchoolDb
    {
        private OSDBContext db;

        public SchoolDb()
        {
            db = new OSDBContext();
        }

        public IEnumerable<School> GetAll()
        {
            return db.Schools.ToList();
        }

        public School GetById(long Id)
        {
            return db.Schools.Find(Id);
        }

        public void Insert(School school)
        {
            db.Schools.Add(school);
            Save();
        }

        public void Update(School school)
        {
            db.Entry(school).State = EntityState.Modified;
            Save();
        }

        public void Delete(long Id)
        {
            School school = db.Schools.Find(Id);
            db.Schools.Remove(school);
            Save();
        }
        public void Save()
        {
            db.SaveChanges();
        }
    }
}
