using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;

namespace BLL
{
    public class CountryBs
    {
        private CountryDb objDb;

        public CountryBs()
        {
            objDb = new DAL.CountryDb();
        }

        public IEnumerable<Country> GetAll()
        {
            return objDb.GetAll();
        }
        public Country GetById(long Id)
        {
            return objDb.GetById(Id);
        }

        public void Inser(Country country)
        {
            objDb.Inser(country);
        }

        public void Delete(long Id)
        {
            objDb.Delete(Id);

        }

        public void Update(Country country)
        {
            objDb.Update(country);

        }
    }
}
