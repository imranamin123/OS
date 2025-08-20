using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class JobCareerLevelTypeDb
    {
        private OSDBContext db;

        public JobCareerLevelTypeDb()
        {
            db = new OSDBContext();
        }

        public IEnumerable<JobCareerLevelType> GetAll()
        {
            return db.JobCareerLevelTypes.ToList();
        }

    }
}
