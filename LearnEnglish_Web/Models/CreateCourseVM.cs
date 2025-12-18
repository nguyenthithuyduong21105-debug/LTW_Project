using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LearnEnglish_Web.Models
{
    public class CreateCourseVM
    {
        public string CourseName { get; set; }
        public string Description { get; set; }

        public int CategoryID { get; set; }
        public int LevelID { get; set; }

        public decimal Price { get; set; }
        public decimal? DiscountPrice { get; set; }

        public string Thumbnail { get; set; }
        public int? Duration { get; set; }

        public List<CourseCategories> Categories { get; set; }
        public List<Levels> Levels { get; set; }
    }

}