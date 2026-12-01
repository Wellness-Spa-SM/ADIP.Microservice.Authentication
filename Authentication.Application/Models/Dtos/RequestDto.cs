using Authentication.Domain.Models.Complex;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Authentication.Application.Models.Dtos
{
    public class RequestDto<TDto> where TDto : class
    {
        [Required]
        public TDto Data { get; set; }

        [Required]
        public SecurityDeviceDetails SecurityDeviceDetails { get; set; }
    }
}
