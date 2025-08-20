using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DTO;
using BLL;

namespace OSMVCUI.Areas.Admin.Controllers
{
    public class CountryController : Controller
    {
        private CountryBs objBs;

        public CountryController()
        {
            objBs = new CountryBs();
        }
        // GET: Admin/Country
        public ActionResult Index()
        {
            var countries = objBs.GetAll();
            return View(countries);
        }

        public ActionResult Delete(long id)
        {
            try
            {
                objBs.Delete(id);
                TempData["Msg"] = "Deleted Successfully";
                return RedirectToAction("Index");
            }
            catch(Exception ex)
            {
                TempData["Msg"] = "Delete Failed: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public ActionResult Edit(long id)
        {
            var country = objBs.GetById(id);
            return View(country);
        }

        [HttpPost]
        public ActionResult Edit( Country country)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    objBs.Update(country);
                    TempData["Msg"] = "Updated Successfully";
                    return RedirectToAction("Index");
                }
                else
                {
                    return View();
                }
            }
            catch(Exception ex)
            {
                TempData["Msg"] = "Update Failed: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public ActionResult Details( long id)
        {
            var country = objBs.GetById(id);
            return View(country);
        }

        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(Country country)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    objBs.Inser(country);
                    TempData["Msg"] = "Country added successfully";
                    return RedirectToAction("Index");
                }
                else
                {
                    //TempData["Msg"] = "Error occured while adding country:";
                    return View();
                }
            }
            catch(Exception ex)
            {
                TempData["Msg"] = "Error occured while adding country: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public string GetCountrySelectList()
        {
            OSDBContext db = new OSDBContext();
            IEnumerable<Country> countries = db.Countries.ToList();

            string list = string.Empty;

            if (countries != null && countries.Count() > 0)
            {
                list = "<option value=" + 0 + ">---Select---</option>";

                foreach (Country country in countries)
                {
                    list += "<option value=" + country.Id + ">" + country.Title + "</option>";
                }
            }

            return list;
        }
    }
}