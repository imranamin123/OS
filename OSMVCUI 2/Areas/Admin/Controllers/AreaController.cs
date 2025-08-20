using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DTO;
using BLL;

namespace OSMVCUI.Areas.Admin.Controllers
{
    public class AreaController : Controller
    {
        AreaBs objBs;
        public AreaController()
        {
            objBs = new AreaBs();
        }   
        // GET: Admin/Area
        public ActionResult Index()
        {
            OSDBContext db = new OSDBContext();
            ViewBag.CountryId = new SelectList(db.Countries.ToList(), "Id", "Title");

            var areas = objBs.GetAll();
            return View(areas);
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
        public ActionResult Details(long id)
        {
            var area = objBs.GetById(id);
            return View(area);

        }

        [HttpGet]
        public ActionResult Edit(long id)
        {
            OSDBContext db = new OSDBContext();
            //ViewBag.CountryId = new SelectList(db.Countries.ToList(), "Id", "Title");
            

            var area = objBs.GetById(id);

            long countryId = db.Cities.Where(x => x.Id == area.City_Id).FirstOrDefault().Country_Id;
            ViewBag.CityId = new SelectList(db.Cities.Where(x => x.Country_Id == countryId).ToList(), "Id", "Title");

            //ViewBag.CityId = new SelectList(db.Cities.Where(x=> x.Id == area.City_Id).ToList(), "Id", "Title");
            //TempData["City"] = city;
            return View(area);
        }

        [HttpPost]
        public ActionResult Edit(Area area)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    objBs.Update(area);
                    TempData["Msg"] = "Edit Successfully";
                    return RedirectToAction("Index");
                }
                else
                {
                    OSDBContext db = new OSDBContext();

                    long countryId = db.Cities.Where(x => x.Id == area.City_Id).FirstOrDefault().Country_Id;
                    ViewBag.CityId = new SelectList(db.Cities.Where(x => x.Country_Id == countryId).ToList(), "Id", "Title");

                    return View();
                }
            }
            catch (Exception ex)
            {
                TempData["Msg"] = "Edit Failed: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public ActionResult Create(long id)
        {
            OSDBContext db = new OSDBContext();
            ViewBag.CityId = new SelectList(db.Cities.Where(x=> x.Country_Id == id).ToList(), "Id", "Title");
            return View();
        }

        [HttpPost]
        public ActionResult Create(Area area)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    objBs.Inser(area);
                    TempData["Msg"] = "Created Successfully";
                    return RedirectToAction("Index");
                }
                else
                {
                    OSDBContext db = new OSDBContext();
                    long cityId = area.City_Id;
                    long countryId =  db.Cities.Where(x => x.Id == cityId).FirstOrDefault().Country_Id;

                    //ViewBag.CountryId = new SelectList(db.Countries.ToList(), "Id", "Title");
                    ViewBag.CityId = new SelectList(db.Cities.Where(x => x.Country_Id == countryId).ToList(),"Id","Title");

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
        public ActionResult GetAreaList(long? id)
        {
            var areas = objBs.GetAll().Where(x => x.City_Id == id).ToList();
            return PartialView("pv_AreaList", areas);
        }

        [HttpGet]
        public string GetAreaSelectList(long? id)
        {
            OSDBContext db = new OSDBContext();
            IEnumerable<Area> areas = db.Areas.Where(x => x.City_Id == id).ToList();

            string list = string.Empty;

            if (areas != null && areas.Count() > 0)
            {
                list = "<option value=" + 0 + ">---Select---</option>";

                foreach (Area area in areas)
                {
                    list += "<option value=" + area.Id + ">" + area.Title + "</option>";
                }
            }

            return list;
        }

    }
}