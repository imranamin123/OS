using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BLL;
using DTO;

namespace OSMVCUI.Areas.User.Controllers
{
    public class SchoolJobsController : Controller
    {
        // GET: User/SchoolJobs
        private JobBs objBs;
        private OSDBContext db;

        public SchoolJobsController()
        {
            objBs = new JobBs();
            db = new OSDBContext();
        }
        public ActionResult Index()
        {
            long userId;
            userId = ((DTO.User)Session["User"]).Id;
            School school = (School) db.Schools.Where(x => x.user_Id == userId && x.HeadBranch_Id == null).ToList().FirstOrDefault();

            IEnumerable<DTO.Job> jobs;

            jobs = objBs.GetBySchoolId(school.Id);
            return View(jobs);
        }

        [HttpGet]
        public ActionResult Details(long id)
        {
            Job job = objBs.GetById(id);
            return View(job);
        }
    }
}