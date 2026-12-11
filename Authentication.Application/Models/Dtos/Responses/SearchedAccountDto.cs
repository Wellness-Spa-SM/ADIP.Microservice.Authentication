using System;
using System.Collections.Generic;
using System.Text;

namespace Authentication.Application.Models.Dtos.Responses
{
    public record SearchedAccountDto
    {
        public AccountBasicDto Account { get; init; }
        public RoleDto Role { get; init; }
    }
}
