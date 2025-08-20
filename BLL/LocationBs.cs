using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;

namespace BLL
{
    public class LocationBs
    {
        private LocationDb objDb;

        public LocationBs()
        {
            objDb = new DAL.LocationDb();
        }

        public IEnumerable<Location> GetAll()
        {
            return objDb.GetAll();
        }
        public Location GetById(long Id)
        {
            return objDb.GetById(Id);
        }

        public void Inser(Location Location)
        {
            objDb.Inser(Location);
        }

        public void Delete(long Id)
        {
            objDb.Delete(Id);

        }

        public void Update(Location Location)
        {
            objDb.Update(Location);

        }
    }
}
