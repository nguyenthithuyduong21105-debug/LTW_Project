using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LearnEnglish_Web.Models; 
namespace LearnEnglish_Web.Controllers
{
    public class CartController : Controller
    {
        // GET: Cart
        public ActionResult Index()
        {
            if (Session["GioHang"] == null)
                return RedirectToAction("Index", "Course");
            List<GioHang> ds = LayGioHang();
            ViewBag.TongTT = TongThanhTien();
            return View(ds);
        }
        public List<GioHang> LayGioHang()
        {
            List<GioHang> ds = Session["GioHang"] as List<GioHang>;
            if (ds == null)
            {
                ds = new List<GioHang>();
                Session["GioHang"] = ds;
            }
            return ds;
        }
        public ActionResult ThemGioHang(int MaKH, string url, int Soluong = 1)
        {
            List<GioHang> ds = LayGioHang();
            GioHang sp = ds.FirstOrDefault(s => s.MaKH == MaKH);
            if (sp == null)
            {
                sp = new GioHang(MaKH, Soluong);
                sp.MaKH = MaKH;
                sp.SoLuong = Soluong;
                ds.Add(sp);
                Session["SoLuong"] = ds.Sum(s => s.SoLuong);
                return Redirect(url);
            }
            else
            {
                // ton tai
                sp.SoLuong += Soluong;
                sp.ThanhTien += Soluong * sp.Gia;
                Session["SoLuong"] = ds.Sum(s => s.SoLuong);
                return Redirect(url);
            }
        }
        public ActionResult CapNhatGioHang(int MaKH, FormCollection f)
        {
            string action = f["action"];
            var giohang = LayGioHang();
            var item = giohang.FirstOrDefault(s => s.MaKH == MaKH);
            if (item != null)
            {
                int soluong = int.Parse(f["soluong"].ToString());
                if (action == "plus")
                    soluong++;
                else if (action == "minus" && soluong > 0)
                    soluong--;
                if (soluong <= 0)
                    giohang.Remove(item);
                else
                {
                    item.SoLuong = soluong;
                    Session["GioHang"] = giohang;
                }
            }
            return RedirectToAction("Index", "Cart");
        }
        private decimal TongThanhTien()
        {
            decimal tt = 0;
            List<GioHang> lis = Session["GioHang"] as List<GioHang>;
            if (lis != null)
            {
                tt = lis.Sum(sp => sp.SoLuong * sp.Gia);
            }
            return tt;
        }
        public ActionResult XoaGioHang(int MaKH)
        {
            List<GioHang> ds = LayGioHang();
            GioHang sp = ds.FirstOrDefault(s => s.MaKH == MaKH);
            if (sp != null)
            {
                ds.RemoveAll(s => s.MaKH == MaKH);
                if (ds.Count == 0)
                    return RedirectToAction("Index", "Cart");
                return RedirectToAction("Index", "Cart");
            }
            return RedirectToAction("Index", "Cart");
        }

    }
}