using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LearnEnglish_Web.Models
{
    public class UserEditProfileVM
    {
        public int UserID { get; set; }

        public string Username { get; set; } // chỉ hiển thị, không cho sửa

        [Required]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public string Phone { get; set; }

        public string Avatar { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }

        public string Gender { get; set; }

        public string RoleName { get; set; } // chỉ hiển thị
    }


}