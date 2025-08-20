using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class EducationTypeDb
    {
        private OSDBContext db;

        public EducationTypeDb()
        {
            db = new OSDBContext();
        }

        public IEnumerable<EducationType> GetAll()
        {
            return db.EducationTypes.ToList();
        }
    }
}
