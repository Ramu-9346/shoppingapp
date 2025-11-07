using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebApplication1.Controllers
{
    public class LoginController : Controller
    {
        // GET: Login
        public ActionResult Registration()
        {
            return View("Register");
        }
        public ActionResult Login()
        {
            return View("Login");
        }
        public ActionResult LoginCheck()
        {

            return RedirectToAction("GetLights", "Lighting");
        }
    }
}