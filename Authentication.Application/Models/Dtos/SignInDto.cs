using Authentication.Common.Constants;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Authentication.Application.Models.Dtos
{
    public class SignInDto
    {
        [Required]
        [StringLength(RegEx.Name.MAX_LENGTH, MinimumLength = RegEx.Name.MIN_LENGTH)]
        public string Username { get; set; }

        [Required]
        [RegularExpression(RegEx.Password.PATTERN)]
        public string Password { get; set; }
    }
}
