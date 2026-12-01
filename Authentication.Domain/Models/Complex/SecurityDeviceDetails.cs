using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Authentication.Domain.Models.Complex
{
    public record SecurityDeviceDetails
    {

        [Required]
        public string DeviceName { get; set; }

        [Required]
        public string IpAddress { get; set; }

        [Required]
        public string Geolocation { get; set; }

        [Required]
        public string UserAgent { get; set; }
    }
}
