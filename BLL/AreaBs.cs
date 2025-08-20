using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;

namespace BLL
{
    public class AreaBs
    {
        private AreaDb objDb;

        public AreaBs()
        {
            objDb = new DAL.AreaDb();
        }

        public IEnumerable<Area> GetAll()
        {
            return objDb.GetAll();
        }
        public Area GetById(long Id)
        {
            return objDb.GetById(Id);
        }

        public void Inser(Area Area)
        {
            objDb.Inser(Area);
        }

        public void Delete(long Id)
        {
            objDb.Delete(Id);
        }

        public void Update(Area Area)
        {
            objDb.Update(Area);
        }
    }
}
