using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DTO;
using BLL;

namespace OSMVCUI.Areas.Admin.Controllers
{
    public class CityController : Controller
    {
        CityBs objBs;

        public CityController()
        {
            objBs = new CityBs();
        }

        // GET: Admin/City
        [HttpGet]
        public ActionResult Index()
        {
            OSDBContext db = new OSDBContext();

            ViewBag.CountryId = new SelectList(db.Countries.ToList(), "Id", "Title");

            
            var cities = objBs.GetAll();
          
            return View(cities);
        }

        [HttpPost]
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
            var city = objBs.GetById(id);
            TempData["City"] = city;
            return View(city);

        }

        [HttpGet]
        public ActionResult Edit(long id)
        {
            OSDBContext db = new OSDBContext();
            //ViewBag.CountryId = new SelectList(db.Countries.ToList(), "Id", "Title");
            ViewBag.CountryId = new SelectList(db.Countries.ToList(), "Id", "Title");
            
            var city = objBs.GetById(id);
            TempData["City"] = city;
            return View(city);
        }

        [HttpPost]
        public ActionResult Edit(City city)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    objBs.Update(city);
                    TempData["Msg"] = "Edit Successfully";
                    return RedirectToAction("Index");
                }
                else
                {
                    OSDBContext db = new OSDBContext();
                    ViewBag.CountryId = new SelectList(db.Countries.ToList(), "Id", "Title");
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
        public ActionResult Create()
        {
            OSDBContext db = new OSDBContext();
            ViewBag.CountryId = new SelectList(db.Countries.ToList(), "Id", "Title");
            return View();
        }

        [HttpPost]
        public ActionResult Create( City city)
        {
            try
            {
                if(ModelState.IsValid)
                {
                    objBs.Inser(city);
                    TempData["Msg"] = "Created Successfully";
                    return RedirectToAction("Index");
                }
                else
                {
                    OSDBContext db = new OSDBContext();
                    ViewBag.CountryId = new SelectList(db.Countries.ToList(), "Id", "Title");
                    return View();
                }
            }
            catch(Exception ex)
            {
                TempData["Msg"] = "Create Failed: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public string GetCitySelectList(long? id)
        {
            OSDBContext db = new OSDBContext();
            IEnumerable<City> cities = db.Cities.Where(x => x.Country_Id == id).ToList();

            string list = string.Empty;

            if (cities != null && cities.Count() > 0)
            {
                list = "<option value=" + 0 + ">---Select---</option>";

                foreach (City city in cities)
                {
                    list += "<option value=" + city.Id + ">" + city.Title + "</option>";
                }
            }

            return list;
        }

        [HttpPost]
        public ActionResult GetCityList(long? id)
        {
            var cities = objBs.GetAll().Where(x => x.Country_Id == id).ToList();
            return PartialView("pv_CityList", cities);
        }

    }
}