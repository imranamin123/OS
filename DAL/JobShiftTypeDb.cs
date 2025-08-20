using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class JobShiftTypeDb
    {
        private OSDBContext db;
        public JobShiftTypeDb()
        {
            db = new OSDBContext();
        }

        public IEnumerable<JobShiftType> GetAll()
        {
            return db.JobShiftTypes.ToList();
        }
    }
}
