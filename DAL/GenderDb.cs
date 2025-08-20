using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class GenderDb
    {
        private OSDBContext db;

        public GenderDb()
        {
            db = new OSDBContext();
        }

        public IEnumerable<Gender> GetAll()
        {
            return db.Genders.ToList();
        }
    }
}
