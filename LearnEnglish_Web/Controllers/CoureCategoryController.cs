using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LearnEnglish_Web.Models; 
namespace LearnEnglish_Web.Controllers
{
    public class CoureCategoryController : Controller
    {
        ENGLISH_WEBEntities3 db = new ENGLISH_WEBEntities3();
        // GET: Category
        public ActionResult _DanhMuc()
        {
            return PartialView();
        }
        public ActionResult _DanhMucTL()
        {
            List<CourseCategories> tl = db.CourseCategories.ToList();
            return PartialView(tl);
        }
        //public ActionResult _DanhMucNXB()
        //{
        //    List<tblNXB> tl = bh.tblNXBs.ToList();
        //    return PartialView(tl);
        //}
        public ActionResult _TimKiemNC()
        {
            List<CourseCategories> tl = db.CourseCategories.ToList();
            return PartialView(tl);
        }
    }
}