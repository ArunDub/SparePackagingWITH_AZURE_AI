using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SparePackaging.Application.Dtos
{
    public class LoginDto
    {
         public string UserName { get; set; }
        [Required(ErrorMessage = "{0} is required")]
        [DataType(DataType.Password)]
        [StringLength(32, ErrorMessage = "{0} can be {1} characters max", MinimumLength = 8)]
        public string Password { get; set; }
    }
}
