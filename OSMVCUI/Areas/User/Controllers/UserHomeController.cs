using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DTO;
using BLL;
using System.Data.Entity.Validation;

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
        public ActionResult Index(int? id)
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
                
                return RedirectToAction("UserHomeEdit", "UserHome", new { area = "User" });
                //return View(school);
            }
            catch(Exception ex)
            {
                TempData["Msg"] = ex.Message;
                return RedirectToAction("Index", "User");
            }
        }

        [HttpGet]
        public ActionResult UserHomeCreate()
        {
            School school = new School();
            return View(school);
        }
        [HttpPost]
        public ActionResult UserHomeCreate(School school)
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
                    return RedirectToAction("Index", "UserHome", new { area = "User" });
                    //return RedirectToAction("Index");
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
        public ActionResult UserHomeEditAdmin(int? id)
        {


            DTO.User user = (DTO.User)Session["User"];
            TempData["FullName"] = user.FirstName + " " + user.LastName;

            var school = new School();
            ViewBag.IsSuperAdmin = true;

            return View("UserHomeEdit", school);
        }

        [HttpGet]
        public ActionResult UserHomeEdit(int? id)
        {
            DTO.User user = (DTO.User)Session["User"];
            TempData["FullName"] = user.FirstName + " " + user.LastName;
            var school = new School();
            //if (user.UserGroupType.Id != 1)
            //{
                if (id == null)
                    school = db.Schools.Where(x => x.user_Id == user.Id && x.HeadBranch_Id == null).ToList().FirstOrDefault();
                else
                    school = db.Schools.Where(x => x.Id == id).ToList().FirstOrDefault();

                if (school == null)
                {
                    school = new School();
                }
                ViewBag.IsSuperAdmin = false;
            //}
            //else
            //{
            //    ViewBag.IsSuperAdmin = true;
            //}

                return View(school);
        }

        [HttpPost]
        public ActionResult UserHomeEdit(School school)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    if (school.Id > 0) {
                        objBs.Update(school);
                        TempData["Msg"] = "Edited Successfully";
                    }
                    else
                    {
                        school.RegistrationDate = DateTime.Now;
                        school.user_Id = ((DTO.User)Session["User"]).Id;
                        school.StatusType_Id = 1;

                        objBs.Insert(school);
                        TempData["Msg"] = "Inserted Successfully";
                    }
                    
                    
                    return RedirectToAction("Index");
                }
                else
                {
                    return View(school);
                }
            }
            catch (DbEntityValidationException dbEx)
            {
                string message = string.Empty;
                foreach (var validationErrors in dbEx.EntityValidationErrors)
                {
                    foreach (var validationError in validationErrors.ValidationErrors)
                    {
                        message += string.Format("Property: {0} Error: {1}", validationError.PropertyName, validationError.ErrorMessage);
                    }
                }
                return RedirectToAction("Index", school);
            }
            catch (Exception ex)
            {
                TempData["Msg"] = "Edit Failed:" + ex.Message;
                return RedirectToAction("Index", school);

            }
        }
    }





}