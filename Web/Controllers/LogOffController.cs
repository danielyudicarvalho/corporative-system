using MVC.Architecture;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVC.Controllers
{
    public class LogOffController : BaseController
    {
        public ActionResult Index()
        {
            return RedirectToAction("LogOff", "Autenticacao");
        }
    }
}