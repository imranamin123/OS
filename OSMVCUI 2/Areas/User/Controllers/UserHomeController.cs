using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DTO;
using BLL;

namespace OSMVCUI.Areas.User.Controllers
{
    public class UserHomeController : Controller
    {
        private DTO.OSDBContext db;
        private SchoolBs objBs;

        public UserHomeController()
        {
            db = new OSDBContext();
            objBs = new SchoolBs();
        }
        // GET: User/UserHome
        public ActionResult Index(long? id)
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
                    school = db.Schools.Where(x => x.user_Id == user.Id && x.HeadBranch_Id == null).ToList().FirstOrDefault();
                }
                //if ((DTO.User)(Session["User"]) != null && ((DTO.User)(Session["User"])).Id !=0)
                if (school == null)
                {
                    school = new School();
                    //school.Id = 0;
                }
                return View(school);
            }
            catch(Exception ex)
            {
                TempData["Msg"] = ex.Message;
                return RedirectToAction("Index", "User");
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

                if (ModelState.IsValid)
                {
                    school.RegistrationDate = DateTime.Now;
                    school.user_Id = ((DTO.User)Session["User"]).Id;
                    school.StatusType_Id = 1;
                    //school.HeadBranch_Id = db.Schools.Where(x => x.user_Id == school.user_Id && x.HeadBranch_Id == null).ToList().FirstOrDefault().Id;

                    objBs.Insert(school);
                    TempData["Msg"] = "Created successfully";
                    return RedirectToAction("Index");
                }
                else
                {
                    return View(school);
                }
            }
            catch (Exception ex)
            {
                TempData["Msg"] = "Created Failed: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public ActionResult Edit()
        {
            DTO.User user = (DTO.User)Session["User"];
            var school = db.Schools.Where(x => x.user_Id == user.Id && x.HeadBranch_Id == null).ToList().FirstOrDefault();
            return View(school);
        }

        [HttpPost]
        public ActionResult Edit(School school)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    objBs.Update(school);
                    TempData["Msg"] = "Edited Successfully";
                    return RedirectToAction("Index");
                }
                else
                {
                    return View(school);
                }
            }
            catch(Exception ex)
            {
                TempData["Msg"] = "Edit Failed:" + ex.Message;
                return RedirectToAction("Index", school);

            }
        }
    }





}