using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class JobTypeDb
    {
        private OSDBContext db;

        public JobTypeDb()
        {
            db = new OSDBContext();
        }

        public IEnumerable<JobType> GetAll()
        {
            return db.JobTypes.ToList();
        }

    }
}
