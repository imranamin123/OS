using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BLL;
using DTO;

namespace OSMVCUI.Areas.Admin.Controllers
{
    public class ApproveJobsController : Controller
    {
        private OSDBContext db;
        private JobBs objBs;
        
        public ApproveJobsController()
        {
            db = new OSDBContext();
            objBs = new JobBs();
        }

        // GET: Admin/ApproveJobs
        [HttpGet]
        public ActionResult ApproveJobsList(int? Status)
        {
            var user = (DTO.User)Session["User"];
            TempData["FullName"] = user.FirstName + " " + user.LastName;

            IEnumerable<DTO.Job> jobs;
            ViewBag.Status = Status == null ? 0 : Status;

            if (Status == null || Status == 0)
            {
                jobs = db.Jobs.ToList();
            }
            else
            {
                jobs = db.Jobs.Where(x => x.StatusType_Id == Status).ToList();
            }


            return View(jobs.OrderByDescending(x => x.PostingDate).ToList());
        }

        [HttpPost]
        public ActionResult ApproveOrRejectAll(List<long> Ids, Int16 Status, int CurrentStatus)
        {
            try
            {
                objBs.ApproveOrReject(Ids, Status);
                TempData["Msg"] = "Operation Successfull";

                IEnumerable<Job> jobs = null;

                if (CurrentStatus == 0)
                {
                    jobs = objBs.GetAll();
                }
                else
                {
                    jobs = objBs.GetAll().Where(x => x.StatusType_Id == CurrentStatus);
                }

                return PartialView("pv_ApproveJobs", jobs);

            }
            catch (Exception ex)
            {
                TempData["Msg"] = "Operation Failed: " + ex.Message;

                IEnumerable<Job> jobs = null;

                if (CurrentStatus == 0)
                {
                    jobs = objBs.GetAll();
                }
                else
                {
                    jobs = objBs.GetAll().Where(x => x.StatusType_Id == CurrentStatus);
                }

                return PartialView("pv_ApproveJobs", jobs);
            }
        }

        [HttpGet]
        public ActionResult Detail(long id)
        {
            Job job = db.Jobs.Find(id);
            //DTO.User user = db.Users.Find(job.user_Id);
            return View(job);
        }

        [HttpGet]
        public ActionResult Edit(long id)
        {
            Job job = db.Jobs.Find(id);
            //DTO.User user = db.Users.Find(Job.user_Id);
            return View(job);
        }

        [HttpPost]
        public ActionResult Edit(Job job)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    objBs.Update(job);
                    TempData["Msg"] = "Edited Successfully";
                    return RedirectToAction("Detail", new { id = job.Id });
                }
                else
                {
                    return View(job);
                }
            }
            catch (Exception ex)
            {
                TempData["Msg"] = "Edit Failed:" + ex.Message;
                return RedirectToAction("Edit", new { id = job.Id });

            }
        }

    }
}