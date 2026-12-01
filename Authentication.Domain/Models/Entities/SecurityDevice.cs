using Authentication.Common.Constants;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using TM.Common.Models.Bases;
using TM.Common.Models.Interfaces;
using TM.Common.Utils;

namespace Authentication.Domain.Models.Entities
{
    public class SecurityDevice : BaseEntity<Guid>, ICreatable
    {
        [Required]
        public string DeviceName { get; set; }

        [Required]
        public string IpAddress { get; set; }

        [Required]
        public string Geolocation { get; set; }

        [Required]
        public string UserAgent { get; set; }

        public DateTime DateTimeCreated => DateTime.UtcNow;
    }
}
