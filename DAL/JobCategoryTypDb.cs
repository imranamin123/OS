using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class JobCategoryTypDb
    {
        private OSDBContext db;

        public JobCategoryTypDb()
        {
            db = new OSDBContext();
        }

        public IEnumerable<JobCategoryType> GetAll()
        {
            return db.JobCategoryTypes.ToList();
        }


    }

}
