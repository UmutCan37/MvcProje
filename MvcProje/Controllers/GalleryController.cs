using BusinessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MvcProje.Controllers
{
    public class GalleryController : Controller
    {
        ImageFileManager ıf = new ImageFileManager(new EFImageFile());
        public ActionResult Index()
        {
            var value = ıf.GetList();
            return View(value);
        }
    }
}