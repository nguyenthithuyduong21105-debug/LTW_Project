using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LearnEnglish_Web.Models; 
namespace LearnEnglish_Web.Controllers
{
    public class AccountController : Controller
    {
        ENGLISH_WEBEntities3 db = new ENGLISH_WEBEntities3();
        public ActionResult Profile()
        {
            // Lấy user hiện đang login
            // Giả sử Username lưu trong Session["Username"] khi login
            var username = Session["Username"] as string;
            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            var user = db.Users
                         .Where(u => u.Username == username && u.IsActive == true)
                         .Select(u => new UserProfileVM
                         {
                             UserID = u.UserID,
                             Username = u.Username,
                             FullName = u.FullName,
                             Email = u.Email,
                             Phone = u.Phone,
                             Avatar = u.Avatar,
                             DateOfBirth = u.DateOfBirth,
                             Gender = u.Gender,
                             RoleName = u.Roles.RoleName
                         })
                         .FirstOrDefault();

            if (user == null)
                return HttpNotFound();

            return View(user);
        }
        public ActionResult EditProfile()
        {
            var username = Session["Username"] as string;
            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            var user = db.Users
                         .Where(u => u.Username == username && u.IsActive == true)
                         .Select(u => new UserEditProfileVM
                         {
                             UserID = u.UserID,
                             Username = u.Username,
                             FullName = u.FullName,
                             Email = u.Email,
                             Phone = u.Phone,
                             Avatar = u.Avatar,
                             DateOfBirth = u.DateOfBirth,
                             Gender = u.Gender,
                             RoleName = u.Roles.RoleName
                         })
                         .FirstOrDefault();

            if (user == null)
                return HttpNotFound();

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditProfile(UserEditProfileVM model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var username = Session["Username"] as string;
            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            var user = db.Users.FirstOrDefault(u => u.UserID == model.UserID && u.Username == username);
            if (user == null)
                return HttpNotFound();

            // 🔒 CHỈ update các field cho phép
            user.FullName = model.FullName;
            user.Email = model.Email;
            user.Phone = model.Phone;
            user.Avatar = model.Avatar;
            user.DateOfBirth = model.DateOfBirth;
            user.Gender = model.Gender;

            db.SaveChanges();

            TempData["Success"] = "Cập nhật thông tin thành công!";
            return RedirectToAction("Profile");
        }
        public ActionResult MyCourses()
        {
            // 1️⃣ Check login
            var username = Session["Username"] as string;
            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            // 2️⃣ Lấy user
            var user = db.Users
                .FirstOrDefault(u => u.Username == username && u.IsActive == true);

            if (user == null)
                return RedirectToAction("Login", "Account");

            // 3️⃣ Lấy khóa học đã đăng ký
            var myCourses = db.Enrollments
                .Where(e => e.UserID == user.UserID)
                .OrderByDescending(e => e.EnrollmentDate)
                .Select(e => new MyCourseVM
                {
                    CourseID = e.CourseID ?? 0,
                    CourseName = e.Courses.CourseName,
                    Thumbnail = e.Courses.Thumbnail,
                    Price = e.Courses.Price,
                    DiscountPrice = e.Courses.DiscountPrice,
                    EnrollmentDate = e.EnrollmentDate,
                    Progress = e.Progress ?? 0,
                    IsCompleted = e.IsCompleted ?? false
                })
                .ToList();

            return View(myCourses);
        }


    }
}