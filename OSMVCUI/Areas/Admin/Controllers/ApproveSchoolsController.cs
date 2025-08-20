using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DTO;
using BLL;

namespace OSMVCUI.Areas.Admin.Controllers
{
    public class ApproveSchoolsController : Controller
    {
        private OSDBContext db;
        private SchoolBs objBs;

        public ApproveSchoolsController()
        {
            db = new OSDBContext();
            objBs = new SchoolBs();
        }
        // GET: Admin/ApproveSchools
        public ActionResult ApproveSchoolsList(int? Status)
        {
            var user = (DTO.User)Session["User"];
            TempData["FullName"] = user.FirstName + " " + user.LastName;

            IEnumerable<School> schools;
            ViewBag.Status = Status == null? 0: Status;

            if(Status == null || Status == 0)
            {
                schools = db.Schools.ToList();
            }
            else
            {
                schools = db.Schools.Where(x => x.StatusType_Id == Status).ToList();
            }
            

            return View(schools.OrderByDescending(x => x.RegistrationDate).OrderBy(x=> x.Country_Id).ThenBy(x => x.City_Id).ThenBy(x=> x.Area_Id).ThenBy(x => x.Location_Id));
        }

        [HttpPost]
        public ActionResult ApproveOrRejectAll(List<long> Ids, Int16 Status, int CurrentStatus)
        {
            try
            {
                objBs.ApproveOrReject(Ids, Status);
                TempData["Msg"] = "Operation Successfull";

                IEnumerable<School> schools = null;

                if(CurrentStatus == 0)
                {
                    schools = objBs.GetAll();
                }
                else
                {
                    schools = objBs.GetAll().Where(x => x.StatusType_Id == CurrentStatus);
                }
                
                return PartialView("pv_ApproveSchools", schools);

            }
            catch (Exception ex)
            {
                TempData["Msg"] = "Operation Failed: " + ex.Message;

                IEnumerable<School> schools = null;

                if (CurrentStatus == 0)
                {
                    schools = objBs.GetAll();
                }
                else
                {
                    schools = objBs.GetAll().Where(x => x.StatusType_Id == CurrentStatus);
                }

                return PartialView("pv_ApproveSchools", schools);
            }
        }

        [HttpGet]
        public ActionResult SchoolDetail(int id)
        {
            School school = db.Schools.Find(id);
            DTO.User user = db.Users.Find(school.user_Id);
            return View(school);
        }

        [HttpGet]
        public ActionResult EditSchoolDetail(int id)
        {
            School school = db.Schools.Find(id);
            //DTO.User user = db.Users.Find(school.user_Id);
            return View(school);
        }

        [HttpPost]
        public ActionResult EditSchoolDetail(School school)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    objBs.Update(school);
                    TempData["Msg"] = "Edited Successfully";
                    return RedirectToAction("SchoolDetail", new { id=school.Id});
                }
                else
                {
                    return View(school);
                }
            }
            catch (Exception ex)
            {
                TempData["Msg"] = "Edit Failed:" + ex.Message;
                return RedirectToAction("SchoolDetail");

            }
        }
    }
}
