using LearnEnglish_Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace LearnEnglish_Web.Controllers
{


    public class LandingController : Controller
    {
        ENGLISH_WEBEntities3 db = new ENGLISH_WEBEntities3();
        private string HashPassword(string password)
        {
            return FormsAuthentication.HashPasswordForStoringInConfigFile(password, "SHA1");
        }
        public ActionResult Index() { return View(); }
        //--------------------------------Đăng nhập --------------------------------------

        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ thông tin";
                return View("~/Views/Landing/Index.cshtml");
            }

            string hashPassword = HashPassword(password);

            var user = db.Users.FirstOrDefault(x =>
                x.Username == username &&
                x.Password == hashPassword &&
                x.IsActive == true);

            if (user == null)
            {
                ViewBag.Error = "Sai tài khoản hoặc mật khẩu";
                return View("~/Views/Landing/Index.cshtml");
            }

            // Lưu session
            Session["UserID"] = user.UserID;
            Session["Username"] = user.Username;
            Session["RoleID"] = user.RoleID;
            Session["SoLuong"] = 0;

            FormsAuthentication.SetAuthCookie(user.Username, true);

            return RedirectToAction("Index", "Home");
        }
        //--------------------------------Đăng xuất ------------------------------------
        public ActionResult Logout()
        {
            Session.Clear();
            FormsAuthentication.SignOut();
            return Redirect("/");
            //return RedirectToAction("Index","BanHang");
        }


        //--------------------------------Đăng ký --------------------------------------
        public ActionResult Register() { return View(); }
        [HttpPost]
        public ActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View("~/Views/Landing/Register.cshtml", model);

            if (db.Users.Any(x => x.Username == model.Username))
            {
                ModelState.AddModelError("", "Tên đăng nhập đã tồn tại");
                return View("~/Views/Landing/Register.cshtml", model);
            }

            Users user = new Users
            {
                Username = model.Username,
                Email = model.Email,
                Password = HashPassword(model.Password),
                FullName = model.Username,
                RoleID = 3,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            db.Users.Add(user);
            db.SaveChanges();

            TempData["Success"] = "Đăng ký thành công";
            return RedirectToAction("Index", "Landing");
        }

    }
}