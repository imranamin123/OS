using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DTO;
using BLL;

namespace OSMVCUI.Areas.Common.Controllers
{
    public class BranchSearchController : Controller
    {
        private OSDBContext db;
        private SchoolBs objBs;

        public BranchSearchController()
        {
            db = new OSDBContext();
            objBs = new SchoolBs();
        }

        // GET: Common/SearchBranch
        [HttpGet]
        public ActionResult Index(int? id)
        {
            try
            {
                var user = (DTO.User)(Session["User"]);
                TempData["Name"] = user.FirstName + " " + user.LastName;

                School school;
                if (id != null)
                {
                    school = db.Schools.Find(id);
                    ((DTO.User)Session["User"]).SearchBranchId = id.Value;
                }
                else
                {
                    
                    school = db.Schools.Find(user.SearchBranchId); // Where(x => x.user_Id == user.Id && x.HeadBranch_Id == null).ToList().FirstOrDefault();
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


        [HttpGet]
        public ActionResult Branches()
        {
            DTO.User user = (DTO.User)Session["User"];
            TempData["Name"] = user.FirstName + " " + user.LastName;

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