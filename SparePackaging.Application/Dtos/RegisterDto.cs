using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SparePackaging.Application.Dtos
{
    public class RegisterDto
    {
        public int? VendorId { get; set; }
        public string UserName { get; set; }

        //[Required(ErrorMessage = "{0} is required")]
        //[DataType(DataType.Password)]
        //[StringLength(32, ErrorMessage = "{0} can be {1} characters max", MinimumLength = 4)]
        public string Password { get; set; }

        //[Compare("Password", ErrorMessage = "Password and Confirmed Password must be same")]
        //[Required(ErrorMessage = "{0} is required")]
        //[DataType(DataType.Password)]
        //[StringLength(32, ErrorMessage = "{0} can be {1} characters max", MinimumLength = 4)]
        public string ConfirmedPassword { get; set; }

        //[Required(ErrorMessage = "{0} is required")]
        //[StringLength(128, ErrorMessage = "{0} can be {1} characters max")]
        public string Email { get; set; }

        //[Required(ErrorMessage = "{0} is required")]
        //[DisplayName("Phone Number")]
        //[StringLength(10, ErrorMessage = "{0} can be {1} numerics max")]
        //[RegularExpression(@"^\d{10}$", ErrorMessage = "Enter a valid 10 digit phone number")]
        public string PhoneNumber { get; set; }
        //[Required(ErrorMessage = "{0} is required")]
        //[StringLength(128, ErrorMessage = "{0} can be {1} charecter max")]
        //[DisplayName("Name")]
        public string Name { get; set; }
        //[StringLength(64, ErrorMessage = "{0} can be {1} charecter max")]
        public string ProfileImage { get; set; }
        //public string Role { get; set; }
    }
}
