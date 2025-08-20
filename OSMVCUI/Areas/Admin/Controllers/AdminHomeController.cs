using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DTO;

namespace OSMVCUI.Areas.Admin.Controllers
{
    public class AdminHomeController : Controller
    {
        // GET: Admin/Home
        public ActionResult Index()
        {
            var user = (DTO.User)Session["User"];
            TempData["FullName"] = user.FirstName + " " + user.LastName;

            return View();
        }



        [AllowAnonymous]
        [HttpGet]
        public string GetSchoolTypeSelectList()
        {
            OSDBContext db = new OSDBContext();
            IEnumerable<SchoolType> SchoolTypes = db.SchoolTypes.ToList();

            string list = string.Empty;

            if (SchoolTypes != null && SchoolTypes.Count() > 0)
            {
               // list = "<option > --Select-- </option>";

                foreach (SchoolType SchoolType in SchoolTypes)
                {
                    list += "<option value=" + SchoolType.Id + ">" + SchoolType.Title + "</option>";
                }
            }

            return list;
        }
    }
}