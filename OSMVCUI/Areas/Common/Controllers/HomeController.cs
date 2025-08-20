using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DTO;
using BLL;

namespace OSMVCUI.Areas.Common.Controllers
{
    [AllowAnonymous]
    public class HomeController : Controller
    {
        private OSDBContext db;

        public HomeController()
        {
            db = new OSDBContext();
        }
        
        // GET: Common/Home
        public ActionResult Index()
        {
            var user = (DTO.User)db.Users.Where(x => x.UserGroup_Id == 4).ToList().FirstOrDefault();
            Session["User"] = user;
            TempData["FullName"] = user.FirstName + " " + user.LastName;
            return View();
        }


    }
}