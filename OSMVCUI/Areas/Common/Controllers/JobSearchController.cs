using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DTO;
using BLL;
using System.Web.Security;

namespace OSMVCUI.Areas.Common.Controllers
{
    [AllowAnonymous]
    public class JobSearchController : Controller
    {
        private OSDBContext db;
        private JobBs objBs;

        public JobSearchController()
        {
            db = new OSDBContext();
            objBs = new JobBs();
        }

        // GET: Common/JobSearch
        [HttpGet]
        public ActionResult Index()
        {
            Session["User"] = (DTO.User)db.Users.Where(x => x.UserGroup_Id == 4).ToList().FirstOrDefault();
            DTO.User user = (DTO.User)Session["User"];
            FormsAuthentication.SetAuthCookie(user.username, false);

            var job = objBs.GetAll();
            //Session["User"] = (DTO.User)db.Users.Where(x => x.UserGroup_Id == 4).ToList().FirstOrDefault();
            return View(job.Where(x => x.StatusType_Id == 2).ToList()); // active
        }

        [HttpGet]
        public ActionResult Detail(long id)
        {
            Job job = objBs.GetById(id);

            return View(job);
        }


        public List<Job> GetJobsListByJobTitle(string jobTitle)
        {
            List<Job> jobs = new List<Job>();
            if (jobTitle != "" && jobTitle != null)
            {
                jobs = db.Jobs.Where(x => x.Title.Contains(jobTitle)).OrderByDescending(x => x.PostingDate).ToList();
            }
            else
            {
                jobs = db.Jobs.OrderByDescending(x => x.PostingDate).ToList();
            }

            return jobs;
        }

        public List<Job> GetJobsListByZone(long? countryId, long? cityId, long? areaId, long? locationId)
        {
            List<School> schools = new List<School>();
            List<Job> jobs = new List<Job>();

            if (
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
                schools = db.Schools.Where(x => x.Country_Id == countryId).ToList();
            }

            else if (
                        (countryId != null || countryId > 0) &&
                        (cityId != null || cityId > 0) &&
                        (areaId == null || areaId == 0) &&
                        (locationId == null || locationId == 0)
                    )
            {
                schools = db.Schools.Where(x => x.Country_Id == countryId && x.City_Id == cityId).ToList();
            }

            else if (
                        (countryId != null || countryId > 0) &&
                        (cityId != null || cityId > 0) &&
                        (areaId != null || areaId > 0) &&
                        (locationId == null || locationId == 0)
                    )
            {
                schools = db.Schools.Where(x => x.Country_Id == countryId && x.City_Id == cityId && x.Area_Id == areaId).ToList();
            }

            else if (
                        (countryId != null || countryId > 0) &&
                        (cityId != null || cityId > 0) &&
                        (areaId != null || areaId > 0) &&
                        (locationId != null || locationId > 0)
                    )
            {
                schools = db.Schools.Where(x => x.Country_Id == countryId && x.City_Id == cityId && x.Area_Id == areaId && x.Location_Id == locationId).ToList();
            }

            if (schools != null && schools.Count > 0)
            {
                foreach (School school in schools)
                {
                    List<Job> thisSchoolJobs = objBs.GetBySchoolId(school.Id).ToList();
                    jobs.AddRange(thisSchoolJobs);
                    //foreach (Job job in thisSchoolJobs)
                    //{
                    //    jobs.Add(job);
                    //}
                }
            }

            //if(schools != null && schools.Count > 0)
            //{
            //    foreach(School school in schools)
            //    {
            //        List<Job> thisSchoolJobs = objBs.GetBySchoolId(school.Id).ToList();

            //        foreach(Job job in thisSchoolJobs)
            //        {
            //            jobs.Add(job);
            //        }
            //    }
            //}
            return jobs.OrderByDescending(x => x.PostingDate).ToList();
        }


        [HttpGet]
        public ActionResult GetJobSearchListByJobTitle(string jobTitle)
        {
            List<Job> jobs = GetJobsListByJobTitle(jobTitle);

            return PartialView("pv_JobSearchList", jobs.Where(x => x.StatusType_Id == 2));
        }

        [HttpGet]
        public ActionResult GetJobSearchList(long? countryId, long? cityId, long? areaId, long? locationId)
        {
            List<Job> jobs = GetJobsListByZone(countryId, cityId, areaId, locationId);

            return PartialView("pv_JobSearchList", jobs.Where(x => x.StatusType_Id == 2));
        }


    }
}