using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;


namespace DTO
{
    public class SchoolValidation
    {
        [Required(ErrorMessage ="Name is required")]
        public string SchoolName { get; set; }

        [Required(ErrorMessage = "PhoneNo is required")]
        public string PhoneNo { get; set; }

        [Required(ErrorMessage = "Address is required")]
        public string Address { get; set; }

        //[Required(ErrorMessage = "Gender is required")]
        public string GenderType_Id { get; set; }

        [Required(ErrorMessage = "Country is required")]
        public string Country_Id { get; set; }

        [Required(ErrorMessage = "City is required")]
        public string City_Id { get; set; }

        //[Required(ErrorMessage = "Area is required")]
        //public string Area_Id { get; set; }

        //[Required(ErrorMessage = "Location is required")]
        //public string Location_Id { get; set; }

        [AllowHtml]
        public string Comments { get; set; }


    }

    [MetadataType(typeof(SchoolValidation))]
    public partial class School
    {
        public IEnumerable<GenderType> GenderTypeList {
            get
            {
                OSDBContext db = new OSDBContext();
                return db.GenderTypes.ToList();
            }
        }

        public IEnumerable<SchoolType> SchoolTypeList
        {
            get
            {
                OSDBContext db = new OSDBContext();
                return db.SchoolTypes.ToList();
            }
        }

        public IEnumerable<Country> CountryList
        {
            get
            {
                OSDBContext db = new OSDBContext();
                return db.Countries.OrderBy(x => x.Title).ToList();
            }
        }

        public IEnumerable<City> CityList
        {
            get
            {
                OSDBContext db = new OSDBContext();
                return db.Cities.Where(x => x.Country_Id == Country_Id).OrderBy(x => x.Title).ToList();
            }
        }

        public IEnumerable<Area> AreaList
        {
            get
            {
                OSDBContext db = new OSDBContext();
                return db.Areas.Where(x => x.City_Id == City_Id).OrderBy(x => x.Title).ToList();
            }
        }

        public IEnumerable<Location> LocationList
        {
            get
            {
                OSDBContext db = new OSDBContext();
                return db.Locations.Where(x => x.Area_Id == Area_Id).OrderBy(x => x.Title).ToList();
            }
        }

        public IEnumerable<StatusType> StatusTypeList
        {
            get
            {
                OSDBContext db = new OSDBContext();
                return db.StatusTypes.ToList();
            }
        }

    }

}
