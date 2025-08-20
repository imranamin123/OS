using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DTO;
using BLL;

namespace OSMVCUI.Areas.Admin.Controllers
{
    public class JobsController : Controller
    {
        private OSDBContext db;
        private JobBs objBs;

        public JobsController()
        {
            db = new OSDBContext();
            objBs = new JobBs();
        }
        // GET: Admin/Jobs
        public ActionResult Index()
        {
            DTO.User user = (DTO.User)Session["User"];
            var jobs = objBs.GetAll();

            return View(jobs);
        }
    }
}