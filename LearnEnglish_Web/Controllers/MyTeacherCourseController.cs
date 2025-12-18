using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LearnEnglish_Web.Controllers
{
    public class MyTeacherCourseController : Controller
    {
        // GET: MyTeacherCourse
        ENGLISH_WEBEntities3 db = new ENGLISH_WEBEntities3();
        public ActionResult Index()
        {
            int teacherId = Convert.ToInt32(Session["UserID"]);

            var courses = db.Courses
                .Include("CourseCategories")
                .Include("Levels")
                .Where(c => c.TeacherID == teacherId)
                .OrderByDescending(c => c.CreatedAt)
                .ToList();

            return View(courses);
        }

        // ==========================
        // CHI TIẾT KHÓA HỌC
        // ==========================
        public ActionResult Details(int id)
        {
            int teacherId = Convert.ToInt32(Session["UserID"]);

            var course = db.Courses
                .Include("CourseCategories")
                .Include("Levels")
                .FirstOrDefault(c => c.CourseID == id && c.TeacherID == teacherId);

            if (course == null)
                return HttpNotFound();

            return View(course);
        }

        // ==========================
        // GET: SỬA KHÓA HỌC
        // ==========================
        public ActionResult Edit(int id)
        {
            int teacherId = Convert.ToInt32(Session["UserID"]);

            var course = db.Courses
                .FirstOrDefault(c => c.CourseID == id && c.TeacherID == teacherId);

            if (course == null)
                return HttpNotFound();

            ViewBag.Categories = db.CourseCategories.ToList();
            ViewBag.Levels = db.Levels.ToList();

            return View(course);
        }

        // ==========================
        // POST: SỬA KHÓA HỌC
        // ==========================
        [HttpPost]

        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, FormCollection form)
        {
            int teacherId = Convert.ToInt32(Session["UserID"]);

            var course = db.Courses.FirstOrDefault(c => c.CourseID == id && c.TeacherID == teacherId);
            if (course == null) return HttpNotFound();

            // Cập nhật các field từ form
            course.CourseName = form["CourseName"];
            course.Description = form["Description"];
            course.Price = decimal.Parse(form["Price"]);
            course.DiscountPrice = string.IsNullOrEmpty(form["DiscountPrice"]) ? (decimal?)null : decimal.Parse(form["DiscountPrice"]);
            course.CategoryID = int.Parse(form["CategoryID"]);
            course.LevelID = int.Parse(form["LevelID"]);
            course.Duration = string.IsNullOrEmpty(form["Duration"]) ? (int?)null : int.Parse(form["Duration"]);

            // ✅ Chỉ update Thumbnail nếu có thay đổi
            if (!string.IsNullOrEmpty(form["Thumbnail"]))
            {
                course.Thumbnail = form["Thumbnail"];
            }

            // ✅ Checkbox IsActive
            course.IsActive = form["IsActive"] != null && form["IsActive"].StartsWith("true");


            db.SaveChanges();
            TempData["Success"] = "Cập nhật khóa học thành công!";
            return RedirectToAction("Index");
        }


        // ==========================
        // XÓA KHÓA HỌC
        // ==========================
        [HttpPost]
        public ActionResult Delete(int id)
        {
            int teacherId = Convert.ToInt32(Session["UserID"]);

            var course =db.Courses
                .FirstOrDefault(c => c.CourseID == id && c.TeacherID == teacherId);

            if (course == null)
                return HttpNotFound();

            db.Courses.Remove(course);
            db.SaveChanges();

            TempData["Success"] = "Đã xóa khóa học.";
            return RedirectToAction("Index");
        }
    }
}