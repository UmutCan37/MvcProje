using BusinessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MvcProje.Controllers
{
    public class AboutController : Controller
    {
        AboutManager ab = new AboutManager(new EFAboutDal());
        public ActionResult Index()
        {
            var value = ab.GetList();
            return View(value);
        }
        [HttpGet]
        public ActionResult AddAbout()
        {
            return View();
        }
        [HttpPost]
        public ActionResult AddAbout(About about)
        {
            ab.AboutAdd(about);
            return RedirectToAction("Index");
        }

        public PartialViewResult AboutPartial()
        {
            return PartialView();
        }
        public ActionResult PassiveAbout(int id)
        {
            var value = ab.GetById(id);
            value.AboutStatus = false;
            ab.AboutUpdate(value);
            return RedirectToAction("Index");
        }
        public ActionResult ActiveAbout(int id)
        {
            var value = ab.GetById(id);
            value.AboutStatus = false;
            ab.AboutUpdate(value);
            return RedirectToAction("Index");
        }
    }
}