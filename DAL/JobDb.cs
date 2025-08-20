using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using System.Data.Entity;

namespace DAL
{
    public class JobDb
    {
        OSDBContext db;
        public JobDb()
        {
            db = new OSDBContext();
        }

        public IEnumerable<Job> GetAll()
        {
            return db.Jobs.ToList();
        }

        public IEnumerable<Job> GetBySchoolId(long Id)
        {
            return db.Jobs.Where(x => x.School_Id == Id).ToList();
        }

        public Job GetById(long Id)
        {
            return db.Jobs.Find(Id);
        }

        public void Insert(Job job)
        {
            db.Jobs.Add(job);
            Save();
        }

        public void Update(Job job)
        {
            db.Entry(job).State = EntityState.Modified;
            Save();
        }

        public void Delete(long Id)
        {
            Job job = db.Jobs.Find(Id);
            db.Jobs.Remove(job);
            Save();
        }

        public void Save()
        {
            db.SaveChanges();
        }
    }
}
