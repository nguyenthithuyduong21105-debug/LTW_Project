using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LearnEnglish_Web.Models {

    public class CourseCheckoutVM
    {
        // User
        public int UserID { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }

        // Course
        public int CourseID { get; set; }
        public string CourseName { get; set; }
        public string Thumbnail { get; set; }
        public decimal Price { get; set; }
        public decimal? DiscountPrice { get; set; }

        // Order
        public decimal FinalPrice => DiscountPrice ?? Price;
    }
}
