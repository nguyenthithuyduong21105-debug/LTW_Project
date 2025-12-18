using LearnEnglish_Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LearnEnglish_Web.Controllers
{
    public class HomeController : Controller
    {
        ENGLISH_WEBEntities3 db = new ENGLISH_WEBEntities3();
        public ActionResult Index()
        {
            var courses = db.Courses
                .Where(c => c.IsActive == true)
                .OrderByDescending(c => c.TotalStudents ?? 0)
                .Take(3)
                .Select(c => new HomeCourseViewModel
                {
                    CourseID = c.CourseID,
                    CourseName = c.CourseName,
                    Description = c.Description,
                    Price = c.Price,
                    DiscountPrice = c.DiscountPrice,
                    Thumbnail = c.Thumbnail,
                    TotalLessons = c.TotalLessons ?? 0,
                    TotalStudents = c.TotalStudents ?? 0
                })
                .ToList();

            return View(courses);
        }


        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}