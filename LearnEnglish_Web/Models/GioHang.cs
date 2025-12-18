using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Razor.Generator;

namespace LearnEnglish_Web.Models
{
    public class GioHang
    {
        public int MaKH { get; set; }
        public string TenKH { get; set; }
        public string Image { get; set; }
        public decimal Gia { get; set; }
        public int SoLuong { get; set; }
        public decimal ThanhTien { get; set; }
        private ENGLISH_WEBEntities3 db = new ENGLISH_WEBEntities3();
        public GioHang(int MaKH, int SoLuong = 1)
        {
            MaKH = MaKH;
            Courses courses = db.Courses.FirstOrDefault(s => s.CourseID == MaKH);
            TenKH  = courses.CourseName;
            Gia = courses.DiscountPrice ?? (decimal)0;
            SoLuong = SoLuong;
            ThanhTien = SoLuong * Gia;
            Image = courses.Thumbnail; 
        }
    }

}