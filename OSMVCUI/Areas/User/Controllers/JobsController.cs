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
    public class JobsController : Controller
    {
        private JobBs objBs;
        private OSDBContext db;

        public JobsController()
        {
            objBs = new JobBs();
            db = new OSDBContext();
        }
        // GET: User/Jobs
        public ActionResult Index()
        {
            //long userId = ((DTO.User)Session["User"]).Id;
            var user = ((DTO.User)Session["User"]);
            TempData["FullName"] = user.FirstName + " " + user.LastName;

            IEnumerable<Job> jobs = new List<Job>();
            var school = db.Schools.Where(x => x.user_Id == user.Id && x.HeadBranch_Id == null).FirstOrDefault();
            if (school != null)
            {
                jobs = db.Jobs.Where(x => x.School_Id == school.Id).OrderByDescending(x => x.Id).ToList();
            }
            ViewBag.School_Id = school == null ? 0 : school.Id;
            return View(jobs);
        }

        [HttpGet]
        public ActionResult Details(long id)
        {
            var job = objBs.GetById(id);
            
            return View(job);
        }

        [HttpGet]
        public ActionResult Create()
        {
            var user = ((DTO.User)Session["User"]);
            TempData["FullName"] = user.FirstName + " " + user.LastName;

            Job job = new Job();
            job.PostingDate = DateTime.Now.Date;
            job.ApplyBefore = DateTime.Now.Date;
            return View(job);
        }

        [HttpPost]
        public ActionResult Create(Job job)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    DTO.User user = (DTO.User)Session["User"];
                    job.School_Id = (db.Schools.Where(x => x.user_Id == user.Id).ToList().FirstOrDefault()).Id;
                    job.PostingDate = DateTime.Now.Date;
                    objBs.Insert(job);
                    TempData["Msg"] = "Saved successfully";
                    return RedirectToAction("Index");
                }
                else
                {
                    return View(job);
                }
            }
            catch (Exception ex)
            {
                TempData["Msg"] = "Insert Failed: " + ex.Message;
                return RedirectToAction("Index");
            }

        }

        [HttpGet]
        public ActionResult Edit(long id)
        {
            var user = ((DTO.User)Session["User"]);
            TempData["FullName"] = user.FirstName + " " + user.LastName;

            var job = db.Jobs.Find(id);
            return View(job);
        }
        [HttpPost]
        public ActionResult Edit(Job job)
        {
            try
            {
                if(ModelState.IsValid)
                {
                    objBs.Update(job);
                    TempData["Msg"] = "Updated successfully";
                    return RedirectToAction("Index");
                }
                else
                {

                    return View(job);
                }
            }
           
            catch (Exception ex)
            {
                TempData["Msg"] = "Update Failed: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public ActionResult Delete(long id)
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
    }
}