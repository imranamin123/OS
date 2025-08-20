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
            Session["User"] = (DTO.User)db.Users.Where(x => x.UserGroup_Id == 4).ToList().FirstOrDefault();
            DTO.User user = (DTO.User)Session["User"];
            TempData["FullName"] = user.FirstName + " " + user.LastName;
            var schools = objBs.GetAll().Where(x => x.StatusType_Id == 2).ToList();
            return View(schools);
        }

        [HttpGet]
        public ActionResult GetSchoolSearchListByName(string schoolName)
        {
            List<School> schools = new List<School>();
            if (schoolName != "" && schoolName != null)
            {
                schools = db.Schools.Where(x => x.SchoolName.Contains(schoolName)).ToList();
            }
            else
            {
                schools = db.Schools.OrderBy(x => x.SchoolName).ToList();
            }
            return PartialView("pv_SchoolSearchList", schools.Where(x => x.StatusType_Id == 2));
        }

        [HttpGet]
        public ActionResult GetSchoolSearchList(int? countryId, int? cityId, int? areaId, int? locationId, string schoolName,int? SchoolTypeId=1)
        {
            List<School> schools = new List<School>();
            if (schoolName != "" && schoolName != null)
            {
                schools = db.Schools.Where(x => x.SchoolName.Contains(schoolName)).ToList();
            }

            else if (
                    (countryId == null || countryId == 0) &&
                    (cityId == null || cityId == 0) &&
                    (areaId == null || areaId == 0) &&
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
                schools = db.Schools.Where(x => x.Country_Id == countryId && x.SchoolType_Id == SchoolTypeId).ToList();
            }

            else if (
                        (countryId != null || countryId > 0) &&
                        (cityId != null || cityId > 0) &&
                        (areaId == null || areaId == 0) &&
                        (locationId == null || locationId == 0)
                    )
            {
                schools = db.Schools.Where(x => x.Country_Id == countryId && x.City_Id == cityId && x.SchoolType_Id == SchoolTypeId).ToList();
            }

            else if (
                        (countryId != null || countryId > 0) &&
                        (cityId != null || cityId > 0) &&
                        (areaId != null || areaId > 0) &&
                        (locationId == null || locationId == 0)
                    )
            {
                schools = db.Schools.Where(x => x.Country_Id == countryId && x.City_Id == cityId && x.Area_Id == areaId && x.SchoolType_Id == SchoolTypeId).ToList();
            }

            else if (
                        (countryId != null || countryId > 0) &&
                        (cityId != null || cityId > 0) &&
                        (areaId != null || areaId > 0) &&
                        (locationId != null || locationId > 0)
                    )
            {
                schools = db.Schools.Where(x => x.Country_Id == countryId && x.City_Id == cityId && x.Area_Id == areaId && x.Location_Id == locationId && x.SchoolType_Id == SchoolTypeId).OrderBy(x => x.SchoolName).ToList();
            }

            return PartialView("pv_SchoolSearchList", schools.Where(x => x.StatusType_Id == 2));
        }

        [HttpGet]
        public ActionResult SchoolSearchDetail(int? id)
        {
            try
            {
                School school;
                if (id != null)
                {
                    school = db.Schools.Find(id);
                    if (school.ImagePath == null || school.ImagePath == string.Empty)
                    {
                        school.ImagePath = "/Images/SchoolBuildings/DefaultImage.jpg";
                    }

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
            TempData["FullName"] = user.FirstName + " " + user.LastName;

            long schoolId = ((DTO.User)Session["User"]).SearchSchoolId;
            School school = db.Schools.Where(x => x.Id == schoolId).ToList().FirstOrDefault();
            IEnumerable<School> branches;
            if (school.HeadBranch_Id == null)
            {
                branches = db.Schools.Where(x => x.HeadBranch_Id == schoolId).ToList();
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