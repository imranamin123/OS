using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;

namespace BLL
{
    public class CityBs
    {
        private CityDb objDb;

        public CityBs()
        {
            objDb = new DAL.CityDb();
        }

        public IEnumerable<City> GetAll()
        {
            return objDb.GetAll();
        }
        public City GetById(long Id)
        {
            return objDb.GetById(Id);
        }

        public void Inser(City City)
        {
            objDb.Inser(City);
        }

        public void Delete(long Id)
        {
            objDb.Delete(Id);

        }

        public void Update(City City)
        {
            objDb.Update(City);

        }
    }
}
