using Authentication.Common.Constants.Enums;
using System.ComponentModel.DataAnnotations;

namespace Authentication.Domain.Models.Complex
{
    public record AuditWriteInfo
    {
        public AuditPrimaryDetails AuditPrimaryDetails { get; set; }
        public SecurityDeviceDetails SecurityDeviceDetails { get; set; }

        [Required]
        public AuditActionType ActionType { get; set; }
    }
}
