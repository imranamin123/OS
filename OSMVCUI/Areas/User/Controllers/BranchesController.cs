using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DTO;
using BLL;

namespace OSMVCUI.Areas.User.Controllers
{
    public class BranchesController : Controller
    {
        private OSDBContext db;
        private SchoolBs objBs;

        public BranchesController()
        {
            db = new OSDBContext();
            objBs = new SchoolBs();
        }

        // GET: User/Branches
        [HttpGet]
        public ActionResult Index()
        {
            DTO.User user = (DTO.User)Session["User"];
            TempData["FullName"] = user.FirstName + " " + user.LastName;

            School school;
            IEnumerable<School> branches=new List<School>();
            
            if (user.SearchSchoolId > 0)
            {
                school = db.Schools.Find(user.SearchSchoolId);
            }
            else
            {
                school = db.Schools.Where(x => x.user_Id == user.Id).ToList().FirstOrDefault();
            }
            
            ViewBag.School_Id = school==null ? 0 : school.Id;
            
            if(school != null)
            {
                branches = db.Schools.Where(x => x.HeadBranch_Id == school.Id).ToList();
            }
            
            return View(branches);
        }

        [HttpGet]
        public ActionResult Details(int id)
        {
            School school = db.Schools.Find(id);
            return View(school);
        }

        [HttpGet]
        public ActionResult BranchEdit(int? id)
        {
            var user = ((DTO.User)Session["User"]);
            TempData["FullName"] = user.FirstName + " " + user.LastName;

            School school = new School();
            if (id > 0)
            {
                school = db.Schools.Find(id);
            }
            return View(school);
        }

        [HttpPost]
        public ActionResult BranchEdit(School school)
        {
            try
            {
                if(ModelState.IsValid)
                {
                    if(school.Id > 0)
                    {
                        objBs.Update(school);
                    }
                    else
                    {
                        school.RegistrationDate = DateTime.Now;
                        school.user_Id = ((DTO.User)Session["User"]).Id;
                        school.StatusType_Id = 1;
                        school.HeadBranch_Id = db.Schools.Where(x => x.user_Id == school.user_Id && x.HeadBranch_Id == null).ToList().FirstOrDefault().Id;

                        objBs.Insert(school);
                    }
                    
                    TempData["Msg"] = "Saved Successfully";
                    return RedirectToAction("Index"); // View(school);
                }
                else
                {
                    return View(school);
                }
            }
            catch(Exception ex)
            {
                TempData["Msg"] = "Edit Failed: " + ex.Message;
                return RedirectToAction("Index");
            }
        }
        [HttpGet]
        public ActionResult Delete(int id)
        {
            try
            {
                objBs.Delete(id);
                TempData["Msg"] = "Deleted Successfully";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Msg"] = "Delete Failed: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public ActionResult Create()
        {
            School school = new School();

            return View(school);
        }

        [HttpPost]
        public ActionResult Create(School school)
        {
            try
            {
                if(ModelState.IsValid)
                {
                    school.RegistrationDate = DateTime.Now;
                    school.user_Id = ((DTO.User)Session["User"]).Id;
                    school.StatusType_Id = 1;
                    school.HeadBranch_Id = db.Schools.Where(x => x.user_Id == school.user_Id && x.HeadBranch_Id == null).ToList().FirstOrDefault().Id;

                    objBs.Insert(school);
                    TempData["Msg"] = "Created Successfully";
                    return RedirectToAction("Index");
                }
                else
                {
                    return View(school);
                }
            }
            catch(Exception ex)
            {
                TempData["Msg"] = "Create Failed: " + ex.Message;
                return RedirectToAction("Index");
            }

        }
    }
}