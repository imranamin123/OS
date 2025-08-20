using BLL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace OSMVCUI.Areas.Admin.Controllers
{
    public class LocationController : Controller
    {
        private LocationBs objBs;
        private OSDBContext db;
        public LocationController()
        {
            objBs = new LocationBs();
            db = new OSDBContext();
        }
        // GET: Admin/Location
        public ActionResult Index()
        {
            ViewBag.CountryId = new SelectList(db.Countries.ToList(), "Id", "Title");

            return View();
        }

        [HttpGet]
        public ActionResult Details(long id)
        {
            var location = objBs.GetById(id);
            return View(location);
        }

        [HttpGet]
        public ActionResult Edit(long id)
        {
            var location = objBs.GetById(id);
            Area area = db.Areas.Where(x => x.Id == location.Area_Id).FirstOrDefault();
            long cityId = area.City_Id;

            ViewBag.AreaId = new SelectList(db.Areas.Where(x => x.City_Id == cityId).ToList(), "Id", "Title");

            return View(location);
        }

        [HttpPost]
        public ActionResult Edit(Location location)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    objBs.Update(location);
                    TempData["Msg"] = "Updated Successfully";
                    return RedirectToAction("Index");
                }
                else
                {
                    Area area = db.Areas.Where(x => x.Id == location.Area_Id).FirstOrDefault();
                    long cityId = area.City_Id;

                    ViewBag.AreaId = new SelectList(db.Areas.Where(x => x.City_Id == cityId).ToList(), "Id", "Title");

                    return View();
                }
            }
            catch (Exception ex)
            {
                TempData["Msg"] = "Update Failed: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public ActionResult Create(long id)
        {
            ViewBag.AreaId = db.Areas.Where(x => x.City_Id == id).ToList();// new SelectList(, "Id", "Title").ToList();
            return View();
        }

        [HttpPost]
        public ActionResult Create(Location location)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    objBs.Inser(location);
                    TempData["Msg"] = "Created Successfully";
                    return RedirectToAction("Index");
                }
                else
                {
                    Area area = db.Areas.Where(x => x.Id == location.Area_Id).FirstOrDefault();
                    ViewBag.AreaId = new SelectList(db.Areas.Where(x => x.City_Id == area.City_Id).ToList(), "Id", "Title");
                    return View();
                }
            }
            catch (Exception ex)
            {
                TempData["Msg"] = "Create Failed: " + ex.Message;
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

        [HttpGet]
        public ActionResult GetLocationList(long? id)
        {
            var locations = objBs.GetAll().Where(x => x.Area_Id == id).ToList();
            return PartialView("pv_LocationList", locations);
        }

        [HttpGet]
        public string GetLocationSelectList(long? id)
        {
            OSDBContext db = new OSDBContext();
            IEnumerable<Location> locations = db.Locations.Where(x => x.Area_Id == id).ToList();

            string list = string.Empty;

            if (locations != null && locations.Count() > 0)
            {
                list = "<option value=" + 0 + ">---Select---</option>";

                foreach (Location location in locations)
                {
                    list += "<option value=" + location.Id + ">" + location.Title + "</option>";
                }
            }

            return list;
        }
    }
}