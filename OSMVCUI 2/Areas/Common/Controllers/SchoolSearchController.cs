using BLL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace OSMVCUI.Areas.Common.Controllers
{
    [AllowAnonymous]
    public class SchoolSearchController : Controller
    {
        private SchoolBs objBs;
        private OSDBContext db;

        public SchoolSearchController()
        {
            objBs = new SchoolBs();
            db = new OSDBContext();
        }

        [HttpGet]
        public ActionResult Index()
        {
            DTO.User user = (DTO.User)Session["User"];
            FormsAuthentication.SetAuthCookie(user.username, false);
            //ViewBag.CountryId = new SelectList(db.Countries.ToList(), "Id", "Title");
            var schools = objBs.GetAll().Where(x => x.StatusType_Id == 2).ToList();
            return View(schools);
        }

        [HttpGet]
        public ActionResult GetSchoolSearchList(long? countryId, long? cityId, long? areaId, long? locationId)
        {
            List<School> schools = new List<School>();

            if (
                    (countryId == null || countryId == 0) && 
                    (cityId == null || cityId == 0 ) && 
                    (areaId == null || areaId == 0 ) && 
                    (locationId == null || locationId == 0)
                )
            {
                schools = db.Schools.OrderBy(x => x.SchoolName).ToList();
            }

            else if (
                        (countryId != null || countryId >= 0) && 
                        (cityId == null || cityId == 0) && 
                        (areaId == null || areaId == 0) && 
                        (locationId == null || locationId == 0)
                    )
            {
                schools = db.Schools.Where(x => x.Country_Id == countryId).ToList();
            }

            else if (
                        (countryId != null || countryId > 0) && 
                        (cityId != null || cityId > 0) && 
                        (areaId == null || areaId == 0) && 
                        (locationId == null || locationId == 0)
                    )
            {
                schools = db.Schools.Where(x => x.Country_Id == countryId && x.City_Id == cityId).ToList();
            }

            else if (
                        (countryId != null || countryId > 0) && 
                        (cityId != null || cityId > 0 ) && 
                        (areaId != null || areaId > 0 ) && 
                        (locationId == null || locationId == 0)
                    )
            {
                schools = db.Schools.Where(x => x.Country_Id == countryId && x.City_Id == cityId && x.Area_Id == areaId).ToList();
            }

            else if (
                        (countryId != null || countryId > 0) && 
                        (cityId != null || cityId > 0) && 
                        (areaId != null || areaId > 0) && 
                        (locationId != null || locationId > 0)
                    )
            {
                schools = db.Schools.Where(x => x.Country_Id == countryId && x.City_Id == cityId && x.Area_Id == areaId && x.Location_Id == locationId).ToList();
            }

            return PartialView("pv_SchoolSearchList", schools.Where(x => x.StatusType_Id == 2));
        }

        [HttpGet]
        public ActionResult SchoolSearchDetail(long? id)
        {
            try
            {
                School school;
                if (id != null)
                {
                    school = db.Schools.Find(id);
                    ((DTO.User)Session["User"]).SearchSchoolId = id.Value;
                }
                else
                {
                    var user = (DTO.User)(Session["User"]);
                    long schoolId = ((DTO.User)Session["User"]).SearchSchoolId;
                    school = db.Schools.Where(x => x.Id == schoolId).ToList().FirstOrDefault();
                }
                //if ((DTO.User)(Session["User"]) != null && ((DTO.User)(Session["User"])).Id !=0)
                if (school == null)
                {
                    school = new School();
                    //school.Id = 0;
                }
                return View(school);
            }
            catch (Exception ex)
            {
                TempData["Msg"] = ex.Message;
                return RedirectToAction("Index", "User");
            }
        }

        public ActionResult Branches()
        {
            DTO.User user = (DTO.User)Session["User"];

            long schoolId = ((DTO.User)Session["User"]).SearchSchoolId;
            School school = db.Schools.Where(x => x.Id == schoolId).ToList().FirstOrDefault();
            IEnumerable<School> branches;
            if (school.HeadBranch_Id == null)
            {
                branches = db.Schools.Where(x=> x.HeadBranch_Id == schoolId).ToList();
            }
            else
            {
                branches = db.Schools.Where(x => x.HeadBranch_Id == school.HeadBranch_Id).ToList();
            }

            //IEnumerable<School> branches = db.Schools.Where(x => x.HeadBranch_Id == user.SearchSchoolId).ToList();
            return View(branches);
        }
    }
}