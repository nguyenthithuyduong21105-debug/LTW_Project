using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LearnEnglish_Web.Models
{
    public class CourseDetailViewModel
    {
        // Thông tin khóa học
        public int CourseID { get; set; }
        public string CourseName { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public decimal? DiscountPrice { get; set; }
        public string Thumbnail { get; set; }
        public int? Duration { get; set; }
        public int? TotalLessons { get; set; }
        public int? TotalStudents { get; set; }
        public decimal? AverageRating { get; set; }

        // Thông tin liên quan
        public string TeacherName { get; set; }
        public string CategoryName { get; set; }
        public string LevelName { get; set; }

        // Danh sách bài học
        // ✅ PHẢI LÀ VIEWMODEL
        public List<CourseLessonVM> Lessons { get; set; }

        // ✅ PHẢI LÀ VIEWMODEL
        public List<CourseTestVM> Tests { get; set; }
    }
    public class CourseLessonVM
    {
        public int LessonID { get; set; }
        public string LessonTitle { get; set; }
        public int? Duration { get; set; }      // ✅ nullable
        public string VideoURL { get; set; }
        public int? SortOrder { get; set; }     // ✅ nullable
    }

    public class CourseTestVM
    {
        public int TestID { get; set; }
        public string TestName { get; set; }
        public int? TotalQuestions { get; set; } // ✅
        public int? Duration { get; set; }       // ✅
        public int? PassingScore { get; set; }   // ✅
    }


}