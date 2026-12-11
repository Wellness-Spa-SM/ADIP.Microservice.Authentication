using Authentication.Common.Constants.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Authentication.Application.Models.Dtos
{
    public record RoleDto
    {
        public RoleType Type { get; init; }
        public string Name { get; init; }
    }
}
