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
    public class LoginController : Controller
    {
        private UserBs objBs;
        private DTO.OSDBContext db;

        public LoginController()
        {
            objBs = new UserBs();
            db = new OSDBContext();
        }
        // GET: Security/Login
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult SignIn(DTO.User user)
        {
            try
            {
                if(Membership.ValidateUser(user.username, user.password))
                {
                    DTO.User loginUser = db.Users.Where(x => x.username == user.username).ToList().FirstOrDefault();

                    Session["User"] = loginUser;

                    FormsAuthentication.SetAuthCookie(user.username,false);
                    long groupId = objBs.GetAll().Where(x => x.username == user.username && x.password == user.password).FirstOrDefault().UserGroup_Id;
                    if (groupId == 2) // Admin
                    {
                        return RedirectToAction("Index", "AdminHome", new { area = "Admin" });
                    }
                    else if (groupId == 3) // User
                    {
                        //var school = db.Schools.Where(x => x.user_Id == myUser.Id).ToList().FirstOrDefault();

                        return RedirectToAction("Index", "UserHome", new { area = "User"});
                    }
                    else
                    {
                        return RedirectToAction("Index","Home",new { area="Common"});
                    }
                }
                else
                {
                    TempData["Msg"] = "Login Failed";
                    return RedirectToAction("Index");
                }
            }
            catch(Exception ex)
            {
                TempData["Msg"] = "Login Failed: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public ActionResult SignOut()
        {
            Session["User"] = null;
            Session["Admin"] = null;
            FormsAuthentication.SignOut();
            return RedirectToAction("Index","Home", new { area="Common"});
        }
    }
}