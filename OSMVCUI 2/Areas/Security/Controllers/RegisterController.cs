using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DTO;
using BLL;
using System.Web.Security;

namespace OSMVCUI.Areas.Security.Controllers
{
    [AllowAnonymous]
    public class RegisterController : Controller
    {
        private UserBs objBs;

        public RegisterController()
        {
            objBs = new UserBs();
        }
        // GET: Security/Security
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(DTO.User user)
        {
            if(ModelState.IsValid)
            {
                user.StatusType_Id = 1;//pending
                user.UserGroup_Id = 3;//user
                objBs.Insert(user);
                System.Web.Security.FormsAuthentication.SetAuthCookie(user.username, false);
                Session["User"] = new OSDBContext().Users.Where(x => x.username == user.username).ToList().FirstOrDefault() ;
                TempData["Msg"] = "Created Successfully";
                return RedirectToAction("Index","UserHome",new { area="User"});
            }
            else
            {
                return View("Index");
            }

        }

    }
}