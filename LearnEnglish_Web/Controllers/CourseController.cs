using LearnEnglish_Web.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LearnEnglish_Web.Controllers
{
    public class CourseController : Controller
    {
        ENGLISH_WEBEntities3 db = new ENGLISH_WEBEntities3();
        //---------------------View index hiển thị khóa học-----------------------
        public ActionResult Index()
        {
            var courses = db.Courses
                .Where(c => c.IsActive == true)
                .OrderByDescending(c => c.TotalStudents ?? 0)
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
        //---------------------Hàm lọc cho danh mục-----------------------
        public ActionResult LocSP(int idloc)
        {
            var courses = db.Courses
                .Where(c => c.CategoryID == idloc && c.IsActive == true)
                .OrderByDescending(c => c.TotalStudents ?? 0)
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

            return View("Index", courses);
        }
        //---------------------Chi tiết sản phẩm-----------------------
        public ActionResult Details(int id)
        {
            var course = db.Courses
                .Include(c => c.CourseCategories)
                .Include(c => c.Levels)
                .Include(c => c.Users)
                .Include(c => c.CourseDetails)
                .Include(c => c.Tests)
                .FirstOrDefault(c => c.CourseID == id && c.IsActive == true);

            if (course == null)
                return HttpNotFound();

            var vm = new CourseDetailViewModel
            {
                CourseID = course.CourseID,
                CourseName = course.CourseName,
                Description = course.Description,
                Price = course.Price,
                DiscountPrice = course.DiscountPrice,
                Thumbnail = course.Thumbnail,
                Duration = course.Duration,
                TotalLessons = course.TotalLessons,
                TotalStudents = course.TotalStudents,
                AverageRating = course.AverageRating,

                CategoryName = course.CourseCategories?.CategoryName,
                LevelName = course.Levels?.LevelName,
                TeacherName = course.Users?.FullName,

                Lessons = course.CourseDetails
                    .OrderBy(l => l.SortOrder)
                    .Select(l => new CourseLessonVM
                    {
                        LessonID = l.LessonID,
                        LessonTitle = l.LessonTitle,
                        Duration = l.Duration,
                        VideoURL = l.VideoURL,
                        SortOrder = l.SortOrder
                    }).ToList(),

                Tests = course.Tests
                    .Select(t => new CourseTestVM
                    {
                        TestID = t.TestID,
                        TestName = t.TestName,
                        TotalQuestions = t.TotalQuestions,
                        Duration = t.Duration,
                        PassingScore = t.PassingScore
                    }).ToList()
            };

            // ===== KHÓA HỌC TƯƠNG TỰ =====
            ViewBag.RelatedCourses = db.Courses
                .Where(c =>
                    c.CategoryID == course.CategoryID &&
                    c.CourseID != course.CourseID &&
                    c.IsActive == true
                )
                .OrderByDescending(c => c.TotalStudents ?? 0)
                .Take(4)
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
            // ===== KIỂM TRA ĐÃ ĐĂNG KÝ CHƯA =====
            bool isEnrolled = false;

            var username = Session["Username"] as string;
            if (!string.IsNullOrEmpty(username))
            {
                var userId = db.Users
                    .Where(u => u.Username == username && u.IsActive ==true)
                    .Select(u => u.UserID)
                    .FirstOrDefault();

                if (userId > 0)
                {
                    isEnrolled = db.Enrollments
                        .Any(e => e.UserID == userId && e.CourseID == id);
                }
            }

            ViewBag.IsEnrolled = isEnrolled;

            return View(vm);
        }


        //---------------------Hàm tìm kiếm nân cao trong lọc sản phẩm-----------------------
        public ActionResult TimKiemSP(string kw, int? chude, string[] gia)
        {
            var query = db.Courses.AsQueryable();

            // 1. Chỉ lấy khóa học đang active
            query = query.Where(c => c.IsActive == true);

            // 2. Tìm theo từ khóa
            if (!string.IsNullOrEmpty(kw))
            {
                query = query.Where(c =>
                    c.CourseName.Contains(kw) ||
                    c.Description.Contains(kw)
                );
            }

            // 3. Lọc theo chủ đề
            if (chude.HasValue)
            {
                query = query.Where(c => c.CategoryID == chude.Value);
            }

            // 4. Lọc theo giá (nhiều checkbox)
            if (gia != null && gia.Length > 0)
            {
                bool g1 = gia.Contains("0-500000");
                bool g2 = gia.Contains("501000-1500000");
                bool g3 = gia.Contains("1501000-4000000");
                bool g4 = gia.Contains(">4000000");

                query = query.Where(c =>
                    (g1 && c.Price >= 0 && c.Price <= 500000) ||
                    (g2 && c.Price > 501000 && c.Price <= 1500000) ||
                    (g3 && c.Price > 1501000 && c.Price <= 4000000) ||
                    (g4 && c.Price > 4000000)
                );
            }


            // 5. Map ViewModel
            var result = query
                .OrderByDescending(c => c.TotalStudents ?? 0)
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

            return View("Index", result);
        }
        //-----------------------------Đăng ký khóa học-------------------------------
        public ActionResult Checkout(int courseId)
        {

            // 1️. Kiểm tra login
            var username = Session["Username"] as string;
            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            // 2️. Lấy user
            var user = db.Users
                .Include(u => u.Roles)
                .FirstOrDefault(u => u.Username == username && u.IsActive == true);
            if (user.Roles == null)
            {
                return new HttpStatusCodeResult(403);
            }

            if (user == null)
                return RedirectToAction("Login", "Account");

            // 3️. Chỉ Student mới được đăng ký
            if (user.Roles.RoleName != "Student")
                return new HttpStatusCodeResult(403, "Chỉ học viên mới được đăng ký khóa học");

            // 4️. Lấy khóa học
            var course = db.Courses
                .FirstOrDefault(c => c.CourseID == courseId && c.IsActive == true);

            if (course == null)
                return HttpNotFound();

            // 5️. Kiểm tra đã đăng ký chưa
            bool isEnrolled = db.Enrollments
                .Any(e => e.UserID == user.UserID && e.CourseID == courseId);

            if (isEnrolled)
            {
                TempData["Error"] = "Bạn đã đăng ký khóa học này rồi.";
                return RedirectToAction("Details", "Course", new { id = courseId });
            }

            // 6️. Tạo ViewModel
            var vm = new CourseCheckoutVM
            {
                UserID = user.UserID,
                FullName = user.FullName,
                Email = user.Email,

                CourseID = course.CourseID,
                CourseName = course.CourseName,
                Thumbnail = course.Thumbnail,
                Price = course.Price,
                DiscountPrice = course.DiscountPrice
            };

            return View(vm);
        }
        //-----------------------------Đăng ký khóa học-------------------------------
        public ActionResult CheckoutCart()
        {
            // 1️⃣ Kiểm tra đăng nhập
            var username = Session["Username"] as string;
            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            // 2️⃣ Lấy user
            var user = db.Users
                .Include(u => u.Roles)
                .FirstOrDefault(u => u.Username == username && u.IsActive == true);

            if (user == null || user.Roles.RoleName != "Student")
                return new HttpStatusCodeResult(403);

            // 3️⃣ Lấy giỏ hàng từ SESSION
            var gioHang = Session["GioHang"] as List<GioHang>;
            if (gioHang == null || !gioHang.Any())
            {
                TempData["Error"] = "Giỏ hàng trống.";
                return RedirectToAction("Index", "Cart");
            }

            ViewBag.TongTT = gioHang.Sum(s => s.SoLuong * s.Gia);

            return View(gioHang); // view xác nhận thanh toán
        }



        //-----------------------------Tạo khóa học ( dành cho giáo viên ) -------------------------------
        public ActionResult Create()
        {
            var model = new CreateCourseVM
            {
                Categories = db.CourseCategories.ToList(),
                Levels = db.Levels.ToList()
            };

            return View(model);
        }

        // ==========================
        // POST: Create Course
        // ==========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CreateCourseVM model, HttpPostedFileBase ThumbnailFile)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = db.CourseCategories.ToList();
                model.Levels = db.Levels.ToList();
                return View(model);
            }

            int teacherId = Convert.ToInt32(Session["UserID"]);

            string thumbnailPath = null;

            if (ThumbnailFile != null && ThumbnailFile.ContentLength > 0)
            {
                // Tạo tên file duy nhất
                var fileName = Path.GetFileName(ThumbnailFile.FileName);
                var uniqueFileName = Guid.NewGuid().ToString() + "_" + fileName;

                // Thư mục lưu ảnh
                var uploadDir = Server.MapPath("~/Content/images/courses/");
                if (!Directory.Exists(uploadDir))
                    Directory.CreateDirectory(uploadDir);

                var filePath = Path.Combine(uploadDir, uniqueFileName);

                // Lưu file
                ThumbnailFile.SaveAs(filePath);

                // Lưu đường dẫn tương đối vào DB
                thumbnailPath = "/Content/images/courses/" + uniqueFileName;
            }

            var course = new Courses
            {
                CourseName = model.CourseName,
                Description = model.Description,
                TeacherID = teacherId,
                CategoryID = model.CategoryID,
                LevelID = model.LevelID,
                Price = model.Price,
                DiscountPrice = model.DiscountPrice,
                Thumbnail = thumbnailPath, // dùng đường dẫn upload
                Duration = model.Duration,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            db.Courses.Add(course);
            db.SaveChanges();

            TempData["Success"] = "Tạo khóa học thành công!";
            return RedirectToAction("Index", "MyTeacher");
        }


        // ==========================
        // Danh sách khóa học giáo viên
        // ==========================

        public ActionResult TeacherCourses()
        {
            int teacherId = Convert.ToInt32(Session["UserID"]);

            var courses = db.Courses
                .Where(c => c.TeacherID == teacherId)
                .ToList();

            return View(courses);
        }

    }
}