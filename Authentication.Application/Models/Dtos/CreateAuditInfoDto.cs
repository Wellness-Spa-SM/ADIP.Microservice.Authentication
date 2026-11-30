using Authentication.Common.Constants.Enums;
using Authentication.Domain.Models.Complex;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Authentication.Application.Models.Dtos
{
    public record CreateAuditInfoDto
    {

        public AuditPrimaryDetails AuditPrimaryDetails { get; set; }
        public SecurityDeviceDetails SecurityDeviceDetails { get; set; }


        [Required]
        public AuditActionType ActionType { get; set; }
    }
}
