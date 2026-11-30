using Authentication.Common.Constants.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Authentication.Domain.Models.Complex
{
    public record AuditPrimaryDetails
    {

        [Required]
        public string AccountId { get; set; }

        [Required]
        public string TableName { get; set; }

        [Required]
        public string RowId { get; set; }

        [Required]
        public string CorrelationId { get; set; }
    }
}
