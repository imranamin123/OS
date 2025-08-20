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
        public ActionResult CityList()
        {
            OSDBContext db = new OSDBContext();

            var user = (DTO.User)Session["User"];
            TempData["FullName"] = user.FirstName + " " + user.LastName;


            ViewBag.CountryId = new SelectList(db.Countries.ToList(), "Id", "Title");

            
            var cities = objBs.GetAll();
          
            return View(cities);
        }

        [HttpGet]
        public ActionResult CityDelete(int id)
        {
            try
            {
                objBs.Delete(id);
                TempData["Msg"] = "Deleted Successfully";
                return RedirectToAction("CityList");
            }
            catch (Exception ex)
            {
                TempData["Msg"] = "Delete Failed: " + ex.Message;
                return RedirectToAction("CityList");
            }
        }

        [HttpGet]
        public ActionResult Details(int id)
        {
            var user = (DTO.User)Session["User"];
            TempData["FullName"] = user.FirstName + " " + user.LastName;

            var city = objBs.GetById(id);
            TempData["City"] = city;
            return View(city);

        }

        [HttpGet]
        public ActionResult CityEdit(int id)
        {
            var user = (DTO.User)Session["User"];
            TempData["FullName"] = user.FirstName + " " + user.LastName;

            OSDBContext db = new OSDBContext();
            //ViewBag.CountryId = new SelectList(db.Countries.ToList(), "Id", "Title");
            ViewBag.CountryId = new SelectList(db.Countries.ToList(), "Id", "Title");
            
            var city = objBs.GetById(id);
            TempData["City"] = city;
            return View(city);
        }

        [HttpPost]
        public ActionResult CityEdit(City city)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    if(city.Id > 0)
                    {
                        objBs.Update(city);
                    }
                    else
                    {
                        objBs.Inser(city);
                    }
                    
                    TempData["Msg"] = "Record saved successfully";
                    return RedirectToAction("CityList");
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
                return RedirectToAction("CityList");
            }
        }

        [HttpGet]
        public ActionResult CityCreate(int id)
        {
            var user = (DTO.User)Session["User"];
            TempData["FullName"] = user.FirstName + " " + user.LastName;

            OSDBContext db = new OSDBContext();
            ViewBag.CountryId = new SelectList(db.Countries.ToList(), "Id", "Title");
            var city = new City();
            city.Id = 0;
            city.Country_Id = id;
            return View("CityCreate", city);
        }

        [HttpPost]
        public ActionResult CityCreate(City city)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    objBs.Inser(city);
                    TempData["Msg"] = "Created Successfully";
                    return Json(city);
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
                TempData["Msg"] = "Create Failed: " + ex.Message;
                return RedirectToAction("CityList");
            }
        }

        [AllowAnonymous]
        [HttpGet]
        public string GetCitySelectList(int? id)
        {
            OSDBContext db = new OSDBContext();
            IEnumerable<City> cities = db.Cities.Where(x => x.Country_Id == id).OrderBy(x => x.Title).ToList();

            string list = string.Empty;

            if (cities != null && cities.Count() > 0)
            {
                list = "<option> --City-- </option>";

                foreach (City city in cities)
                {
                    list += "<option value=" + city.Id + ">" + city.Title + "</option>";
                }
            }

            return list;
        }

        [HttpPost]
        public ActionResult GetCityList(int? id)
        {
            var cities = objBs.GetAll().Where(x => x.Country_Id == id).ToList();
            return PartialView("pv_CityList", cities);
        }

    }
}