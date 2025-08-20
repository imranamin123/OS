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
        public ActionResult AreaList()
        {

            var user = (DTO.User)Session["User"];
            TempData["FullName"] = user.FirstName + " " + user.LastName;

            OSDBContext db = new OSDBContext();
            ViewBag.CountryId = new SelectList(db.Countries.ToList(), "Id", "Title");

            var areas = objBs.GetAll();
            return View(areas);
        }

        [HttpGet]
        public ActionResult AreaDelete(int id)
        {
            try
            {
                objBs.Delete(id);
                TempData["Msg"] = "Deleted Successfully";
                return RedirectToAction("AreaList");
            }
            catch (Exception ex)
            {
                TempData["Msg"] = "Delete Failed: " + ex.Message;
                return RedirectToAction("AreaList");
            }
        }

        [HttpGet]
        public ActionResult Details(int id)
        {
            var user = (DTO.User)Session["User"];
            TempData["FullName"] = user.FirstName + " " + user.LastName;

            var area = objBs.GetById(id);
            return View(area);

        }


        [HttpGet]
        public ActionResult AreaEdit(int id)
        {
            var user = (DTO.User)Session["User"];
            TempData["FullName"] = user.FirstName + " " + user.LastName;

            OSDBContext db = new OSDBContext();
            //ViewBag.CountryId = new SelectList(db.Countries.ToList(), "Id", "Title");


            var area = objBs.GetById(id);

            long countryId = db.Cities.Where(x => x.Id == area.City_Id).FirstOrDefault().Country_Id;
            ViewBag.CityId = new SelectList(db.Cities.Where(x => x.Country_Id == countryId).ToList(), "Id", "Title");
            ViewBag.CountryId = countryId;

            //ViewBag.CityId = new SelectList(db.Cities.Where(x=> x.Id == area.City_Id).ToList(), "Id", "Title");
            //TempData["City"] = city;
            return View(area);
        }

        [HttpPost]
        public ActionResult AreaEdit(Area area)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    objBs.Update(area);
                    TempData["Msg"] = "Edit Successfully";
                    return RedirectToAction("AreaList");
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
                return RedirectToAction("AreaList");
            }
        }

        [HttpGet]
        public ActionResult AreaCreate(int id)
        {
            var user = (DTO.User)Session["User"];
            TempData["FullName"] = user.FirstName + " " + user.LastName;

            OSDBContext db = new OSDBContext();
            ViewBag.CityId = new SelectList(db.Cities.Where(x => x.Country_Id == id).ToList(), "Id", "Title");
            ViewBag.CountryId = id;
            var area = new Area();
            return View(area);
        }

        [HttpPost]
        public ActionResult AreaCreate(Area area)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    objBs.Inser(area);
                    TempData["Msg"] = "Created Successfully";
                    return RedirectToAction("AreaList");
                }
                else
                {
                    OSDBContext db = new OSDBContext();
                    long cityId = area.City_Id;
                    long countryId = db.Cities.Where(x => x.Id == cityId).FirstOrDefault().Country_Id;

                    //ViewBag.CountryId = new SelectList(db.Countries.ToList(), "Id", "Title");
                    ViewBag.CityId = new SelectList(db.Cities.Where(x => x.Country_Id == countryId).ToList(), "Id", "Title");

                    return View();
                }
            }
            catch (Exception ex)
            {
                TempData["Msg"] = "Create Failed: " + ex.Message;
                return RedirectToAction("AreaList");
            }
        }



        //[HttpGet]
        //public ActionResult Edit(int id, long countryId=0)
        //{
        //    OSDBContext db = new OSDBContext();
        //    //ViewBag.CountryId = new SelectList(db.Countries.ToList(), "Id", "Title");


        //    var area = objBs.GetById(id);
        //    if (area == null) area = new Area();
        //    if (countryId == 0)
        //    {
        //        countryId = db.Cities.Where(x => x.Id == area.City_Id).FirstOrDefault().Country_Id;
        //    }

        //    ViewBag.CityId = new SelectList(db.Cities.Where(x => x.Country_Id == countryId).ToList(), "Id", "Title");

        //    //ViewBag.CityId = new SelectList(db.Cities.Where(x=> x.Id == area.City_Id).ToList(), "Id", "Title");
        //    //TempData["City"] = city;
        //    return View(area);
        //}

        //[HttpPost]
        //public ActionResult Edit(Area area)
        //{
        //    try
        //    {
        //        if (ModelState.IsValid)
        //        {
        //            if (area.Id > 0)
        //            {
        //                objBs.Update(area);
        //            }
        //            else
        //            {
        //                objBs.Inser(area);
        //            }
        //            TempData["Msg"] = "Saved Successfully";
        //            return RedirectToAction("AreaList");
        //        }
        //        else
        //        {
        //            OSDBContext db = new OSDBContext();

        //            long countryId = db.Cities.Where(x => x.Id == area.City_Id).FirstOrDefault().Country_Id;
        //            ViewBag.CityId = new SelectList(db.Cities.Where(x => x.Country_Id == countryId).ToList(), "Id", "Title");

        //            return RedirectToAction("AreaList");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        TempData["Msg"] = "Edit Failed: " + ex.Message;
        //        return RedirectToAction("AreaList");
        //    }
        //}

        //[HttpGet]
        //public ActionResult Create(int id)
        //{
        //    OSDBContext db = new OSDBContext();
        //    ViewBag.CityId = new SelectList(db.Cities.Where(x=> x.Country_Id == id).ToList(), "Id", "Title");

        //    return RedirectToAction("Edit", new { id=0, countryId = id });
        //    //return View("Edit",AreaId);
        //}

        //[HttpPost]
        //public ActionResult Create(Area area)
        //{
        //    try
        //    {
        //        if (ModelState.IsValid)
        //        {
        //            objBs.Inser(area);
        //            TempData["Msg"] = "Created Successfully";
        //            return RedirectToAction("Index");
        //        }
        //        else
        //        {
        //            OSDBContext db = new OSDBContext();
        //            long cityId = area.City_Id;
        //            long countryId =  db.Cities.Where(x => x.Id == cityId).FirstOrDefault().Country_Id;

        //            //ViewBag.CountryId = new SelectList(db.Countries.ToList(), "Id", "Title");
        //            ViewBag.CityId = new SelectList(db.Cities.Where(x => x.Country_Id == countryId).ToList(),"Id","Title");

        //            return View();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        TempData["Msg"] = "Create Failed: " + ex.Message;
        //        return RedirectToAction("Index");
        //    }
        //}


        [HttpGet]
        public ActionResult GetAreaList(int? id)
        {
            var user = (DTO.User)Session["User"];
            TempData["FullName"] = user.FirstName + " " + user.LastName;

            var areas = objBs.GetAll().Where(x => x.City_Id == id).ToList();
            return PartialView("pv_AreaList", areas);
        }

        [AllowAnonymous]
        [HttpGet]
        public string GetAreaSelectList(int? id)
        {   
            OSDBContext db = new OSDBContext();
            IEnumerable<Area> areas = db.Areas.Where(x => x.City_Id == id).OrderBy(x => x.Title).ToList();

            string list = string.Empty;

            if (areas != null && areas.Count() > 0)
            {
                list = "<option > --Area-- </option>";

                foreach (Area area in areas)
                {
                    list += "<option value=" + area.Id + ">" + area.Title + "</option>";
                }
            }

            return list;
        }

    }
}