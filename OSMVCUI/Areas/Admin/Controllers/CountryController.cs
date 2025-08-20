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
            var user = (DTO.User)Session["User"];
            TempData["FullName"] = user.FirstName + " " + user.LastName;

            var countries = objBs.GetAll();
            return View(countries);
        }

        public ActionResult Delete(int id)
        {
            try
            {
                objBs.Delete(id);
                TempData["Msg"] = "Record deleted successfully";
                return RedirectToAction("Index");
            }
            catch(Exception ex)
            {
                TempData["Msg"] = "Delete Failed: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var user = (DTO.User)Session["User"];
            TempData["FullName"] = user.FirstName + " " + user.LastName;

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
                    if (country.Id > 0)
                    {
                        objBs.Update(country);
                    }
                    else
                    {
                        objBs.Inser(country);
                    }
                    TempData["Msg"] = "Record saved successfully";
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

        //[HttpGet]
        //public ActionResult Details( int id)
        //{
        //    var country = objBs.GetById(id);
        //    return View(country);
        //}

        [HttpGet]
        public ActionResult Create()
        {
            var user = (DTO.User)Session["User"];
            TempData["FullName"] = user.FirstName + " " + user.LastName;

            var mode = new Country();
            return View("Edit",mode);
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
                TempData["Msg"] = "Error occurred while adding country: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        [AllowAnonymous]
        [HttpGet]
        public string GetCountrySelectList()
        {
            OSDBContext db = new OSDBContext();
            IEnumerable<Country> countries = db.Countries.OrderBy(x => x.Title).ToList();

            string list = string.Empty;

            if (countries != null && countries.Count() > 0)
            {
                list = "<option > --Country-- </option>";

                foreach (Country country in countries)
                {
                    list += "<option value=" + country.Id + ">" + country.Title + "</option>";
                }
            }

            return list;
        }
    }
}