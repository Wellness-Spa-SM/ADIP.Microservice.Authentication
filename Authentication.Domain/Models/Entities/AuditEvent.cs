using Authentication.Common.Constants;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using TM.Common.Models.Bases;

namespace Authentication.Domain.Models.Entities
{
    public class AuditEvent: BaseEntity<long>
    {
        [Required]
        [StringLength(RegEx.Name.MAX_LENGTH, MinimumLength = RegEx.Name.MIN_LENGTH)]
        public string TableName { get; set; }

        [Required]
        [StringLength(RegEx.Name.MAX_LENGTH, MinimumLength = RegEx.Name.MIN_LENGTH)]
        public string RowId { get; set; }

        [Required]
        public Guid ActionId { get; set; }
        
        [StringLength(RegEx.Guid.MAX_LENGTH_1, MinimumLength = RegEx.Guid.MAX_LENGTH_1)]
        public string ActedBy { get; set; }

        [Required]
        public Guid ActedDeviceId { get; set; }

        [Required]
        public DateTimeOffset DateTimeActed { get; set; }

        public string? AffectedColumns { get; set; }

        [Required]
        [StringLength(RegEx.Name.MAX_LENGTH, MinimumLength = RegEx.Name.MIN_LENGTH)]
        public string CorrelationId { get; set; }

        [Required]
        [StringLength(RegEx.Name.MAX_LENGTH, MinimumLength = RegEx.Name.MIN_LENGTH)]
        public string SessionId { get; set; }
    }
}
