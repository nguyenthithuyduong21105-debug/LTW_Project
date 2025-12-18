using LearnEnglish_Web.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LearnEnglish_Web.Controllers
{
    public class OrderController : Controller
    {
        ENGLISH_WEBEntities3 db = new ENGLISH_WEBEntities3();
        //-----------------------------------Tạo đơn hàng -------------------------------------------------
        // GET: Order
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateOrder(int courseId)
        {
            // 1️⃣ Kiểm tra login
            var username = Session["Username"] as string;
            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            // 2️⃣ Lấy user
            var user = db.Users
                .Include(u => u.Roles)
                .FirstOrDefault(u => u.Username == username && u.IsActive == true);

            if (user == null)
                return RedirectToAction("Login", "Account");

            // 3️⃣ Chỉ Student được mua
            if (user.Roles.RoleName != "Student")
                return new HttpStatusCodeResult(403);

            // 4️⃣ Lấy khóa học
            var course = db.Courses
                .FirstOrDefault(c => c.CourseID == courseId && c.IsActive == true);

            if (course == null)
                return HttpNotFound();

            // 5️⃣ Đã đăng ký thì chặn
            bool isEnrolled = db.Enrollments
                .Any(e => e.UserID == user.UserID && e.CourseID == courseId);

            if (isEnrolled)
            {
                TempData["EnrollMessage"] = "Bạn đã đăng ký khóa học này rồi.";
                return RedirectToAction("Details", "Course", new { id = courseId });
            }

            // 6️⃣ Tính tiền
            decimal finalPrice = course.DiscountPrice ?? course.Price;

            // 7️⃣ Tạo Order
            var order = new Orders
            {
                UserID = user.UserID,
                TotalAmount = finalPrice,
                ShippingFee = 0,
                PaymentMethod = "Online",
                OrderStatus = "Pending",
                CreatedAt = DateTime.Now
            };

            db.Orders.Add(order);
            db.SaveChanges();

            // 8️⃣ Chuyển sang trang thanh toán
            return RedirectToAction("Payment", new { orderId = order.OrderID, courseId });
        }
        //-----------------------------------Tạo đơn hàng cho giỏ hàng-------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateOrderCart()
        {
            var username = Session["Username"] as string;
            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            var user = db.Users.FirstOrDefault(u => u.Username == username && u.IsActive == true);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var gioHang = Session["GioHang"] as List<GioHang>;
            if (gioHang == null || !gioHang.Any())
                return RedirectToAction("Index", "Cart");

            using (var tran = db.Database.BeginTransaction())
            {
                try
                {
                    decimal tongTien = gioHang.Sum(s => s.SoLuong * s.Gia);

                    // 1️⃣ Tạo ORDER
                    Orders order = new Orders
                    {
                        UserID = user.UserID,
                        TotalAmount = tongTien,
                        ShippingFee = 0,
                        PaymentMethod = "Online",
                        OrderStatus = "Pending",
                        CreatedAt = DateTime.Now
                    };

                    db.Orders.Add(order);
                    db.SaveChanges();

                    // 2️⃣ Tạo ORDER DETAILS (từ Session)
                    foreach (var item in gioHang)
                    {
                        db.OrderDetails.Add(new OrderDetails
                        {
                            OrderID = order.OrderID,
                            ProductID = item.MaKH,
                            UnitPrice = item.Gia,
                            Quantity = item.SoLuong
                        });
                    }

                    db.SaveChanges();
                    tran.Commit();

                    return RedirectToAction("PaymentCart", new { orderId = order.OrderID });
                }
                catch
                {
                    tran.Rollback();
                    TempData["Error"] = "Lỗi tạo đơn hàng.";
                    return RedirectToAction("Index", "Cart");
                }
            }
        }
        public ActionResult PaymentCart(int orderId)
        {
            var username = Session["Username"] as string;
            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            var user = db.Users.FirstOrDefault(u => u.Username == username && u.IsActive == true );
            if (user == null)
                return RedirectToAction("Login", "Account");

            var order = db.Orders
                .Include(o => o.OrderDetails)
                .FirstOrDefault(o => o.OrderID == orderId && o.UserID == user.UserID);

            if (order == null)
                return HttpNotFound();

            return View(order);
        }


        public ActionResult Payment(int orderId, int courseId)
        {
            var order = db.Orders.Find(orderId);
            if (order == null) return HttpNotFound();

            ViewBag.CourseId = courseId;
            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ConfirmPayment(int orderId, int courseId)
        {
            var username = Session["Username"] as string;
            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            var user = db.Users.FirstOrDefault(u => u.Username == username && u.IsActive == true);
            if (user == null)
                return RedirectToAction("Login", "Account");

            using (var tran = db.Database.BeginTransaction())
            {
                try
                {
                    // 1️⃣ Lấy đơn hàng
                    var order = db.Orders.FirstOrDefault(o => o.OrderID == orderId && o.UserID == user.UserID);
                    if (order == null)
                        return HttpNotFound();

                    // 2️⃣ Nếu đã Paid thì không xử lý lại
                    if (order.OrderStatus == "Paid")
                    {
                        TempData["Message"] = "Đơn hàng đã được thanh toán.";
                        return RedirectToAction("Details", "Course", new { id = courseId });
                    }

                    // 3️⃣ Cập nhật trạng thái đơn hàng
                    order.OrderStatus = "Paid";
                    db.SaveChanges();

                    // 4️⃣ Kiểm tra đã enroll chưa
                    bool isEnrolled = db.Enrollments
                        .Any(e => e.UserID == user.UserID && e.CourseID == courseId);

                    if (!isEnrolled)
                    {
                        // 5️⃣ Tạo Enroll
                        db.Enrollments.Add(new Enrollments
                        {
                            UserID = user.UserID,
                            CourseID = courseId,
                            EnrollmentDate = DateTime.Now,
                            Progress = 0,
                            IsCompleted = false
                        });

                        // 6️⃣ Tăng số học viên
                        var course = db.Courses.FirstOrDefault(c => c.CourseID == courseId);
                        if (course != null)
                            course.TotalStudents = (course.TotalStudents ?? 0) + 1;

                        db.SaveChanges();
                    }

                    tran.Commit();

                    TempData["Success"] = "Thanh toán thành công! Bạn đã được đăng ký khóa học 🎉";
                    return RedirectToAction("Success", "Order", new { orderId = orderId });
                }
                catch
                {
                    tran.Rollback();
                    TempData["Error"] = "Có lỗi xảy ra khi xác nhận thanh toán.";
                    return RedirectToAction("Checkout", "Course", new { courseId = courseId });
                }
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ConfirmPaymentCart(int orderId)
        {
            var username = Session["Username"] as string;
            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            var user = db.Users.FirstOrDefault(u => u.Username == username && u.IsActive == true);
            if (user == null)
                return RedirectToAction("Login", "Account");

            using (var tran = db.Database.BeginTransaction())
            {
                try
                {
                    var order = db.Orders
                        .Include(o => o.OrderDetails)
                        .FirstOrDefault(o => o.OrderID == orderId && o.UserID == user.UserID);

                    if (order == null)
                        return HttpNotFound();

                    if (order.OrderStatus == "Paid")
                        return RedirectToAction("Success", new { orderId });

                    // 1️⃣ Cập nhật trạng thái đơn
                    order.OrderStatus = "Paid";
                    db.SaveChanges();

                    // 2️. Enroll từng khóa học
                    foreach (var item in order.OrderDetails)
                    {
                        bool daHoc = db.Enrollments
                            .Any(e => e.UserID == user.UserID && e.CourseID == item.ProductID);

                        if (!daHoc)
                        {
                            db.Enrollments.Add(new Enrollments
                            {
                                UserID = user.UserID,
                                CourseID = item.ProductID,
                                EnrollmentDate = DateTime.Now,
                                Progress = 0,
                                IsCompleted = false
                            });
                            // 6️⃣ Tăng số học viên
                            var course = db.Courses.FirstOrDefault(c => c.CourseID == item.ProductID);
                            if (course != null)
                                course.TotalStudents = (course.TotalStudents ?? 0) + 1;
                        }
                    }

                    // 3️⃣ XÓA GIỎ HÀNG SESSION
                    Session["GioHang"] = null;
                    Session["SoLuong"] = 0;

                    db.SaveChanges();
                    tran.Commit();

                    return RedirectToAction("Success", new { orderId });
                }
                catch
                {
                    tran.Rollback();
                    TempData["Error"] = "Thanh toán thất bại.";
                    return RedirectToAction("PaymentCart", new { orderId });
                }
            }
        }

        public ActionResult Success(int orderId)
        {
            var username = Session["Username"] as string;
            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            var user = db.Users.FirstOrDefault(u => u.Username == username && u.IsActive == true);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var order = db.Orders
                .FirstOrDefault(o => o.OrderID == orderId && o.UserID == user.UserID);

            if (order == null)
                return HttpNotFound();

            return View(order);
        }


    }
}