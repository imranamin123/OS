using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DTO;
using BLL;

using System.Web.Security;
using System.Data.Entity;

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
            user.username = user.username.ToLower();

            if(ModelState.IsValid)
            {
                var db = new OSDBContext();
                user.StatusType_Id = 1;//pending
                user.UserGroup_Id = 2;// school admin

                var userFound = db.Users.Where(x => x.username == user.username.ToLower()).FirstOrDefault();

                if (userFound != null)
                {
                    TempData["Msg"] = "username already exists";
                    //return View("Register","Security");
                    return RedirectToAction("Index", "Register", new { area = "Security" });
                }
                else
                {
                    objBs.Insert(user);
                    System.Web.Security.FormsAuthentication.SetAuthCookie(user.username, false);
                    Session["User"] = db.Users.Where(x => x.username == user.username).ToList().FirstOrDefault();
                    TempData["Msg"] = "Created Successfully";
                }
                return RedirectToAction("UserHomeEdit", "UserHome",new { area="User"});
                //return RedirectToAction("Index", "UserHome", new { area = "User" });
                
            }
            else
            {
                return View("Index");
            }

        }

        [HttpGet]
        public ActionResult ChangePassword()
        {
            var user = ((DTO.User)Session["User"]);
            TempData["FullName"] = user.FirstName + " " + user.LastName;

            OSDBContext db = new OSDBContext();
            DTO.User loginUser = (DTO.User)Session["User"];

            return View(loginUser);
        }

        [HttpPost]
        public JsonResult ChangePassword(string oldPassword, string newPassword)
        {
            response res = new response();
            try
            {
                var LoginUser = (DTO.User) Session["User"];
                int HttpStatusCode = objBs.ChangePassword(LoginUser.Id, oldPassword, newPassword);
                if (HttpStatusCode == 200) // Ok = 200
                {
                    res.status = true;
                    res.HttpStatusCode = 200;
                    res.resMessage = "Password changed successfully!";
                }
                else if (HttpStatusCode == 401) //Unauthorized = 401
                {
                    res.status = false;
                    res.HttpStatusCode = 401;
                    res.resMessage = "Invalid old password";
                }
                else
                {
                    res.status = false;
                    res.HttpStatusCode = 400;
                    res.resMessage = "Some error accrued in changing password!";

                }

                return Json(res, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //[HttpGet]
        //public string GetPassword(long id)
        //{
        //    string password = objBs.GetPassword(id);
        //    return password;
        //}

        //[HttpPost]
        //public ActionResult ChangePassword(DTO.User user)
        //{

        //    try
        //    {

        //        if (ModelState.IsValid)
        //        {
        //            OSDBContext db = new OSDBContext();
        //            DTO.User loginUser = db.Users.Where(x => x.username == user.username).ToList().FirstOrDefault();

        //            if (loginUser != null) {
        //                loginUser.password = user.password;
        //                loginUser.ConfirmPassword = user.password;
        //                db.Entry(loginUser).State = EntityState.Modified;
        //                db.SaveChanges();
        //            }

        //            TempData["Msg"] = "Password changed successfully";
        //            return RedirectToAction("ChangePassword", "Register", new { area = "Security" });
        //        }
        //        else
        //        {
        //            TempData["Msg"] = "Error";
        //            return View(user);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        TempData["Msg"] = "Password is not changed. Error: " + ex.Message;
        //        return RedirectToAction("ChangePassword");
        //    }
        //}

    }


    public class response
    {
        public bool status { get; set; }
        public Int64 id { get; set; }
        public int HttpStatusCode { get; set; }
        public string resMessage { get; set; }
        public object resObj { get; set; }
        public List<object> resObjList { get; set; }
    }
}