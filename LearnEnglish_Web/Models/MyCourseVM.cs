using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LearnEnglish_Web.Models
{
    public class MyCourseVM
    {
        public int CourseID { get; set; }
        public string CourseName { get; set; }
        public string Thumbnail { get; set; }

        public decimal Price { get; set; }
        public decimal? DiscountPrice { get; set; }

        public DateTime? EnrollmentDate { get; set; }
        public int Progress { get; set; }
        public bool IsCompleted { get; set; }
    }

}