using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LearnEnglish_Web.Models
{
    public class KhoaHoc : Courses
    {

        public List<CourseCategories> ListLoai { get; set; }
        //public List<tblNXB> ListNXB { get; set; }
    }
}