using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LearnEnglish_Web.Models
{
    public class HomeCourseViewModel
    {
        public int CourseID { get; set; }
        public string CourseName { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public decimal? DiscountPrice { get; set; }
        public string Thumbnail { get; set; }
        public int TotalLessons { get; set; }
        public int TotalStudents { get; set; }
    }

}