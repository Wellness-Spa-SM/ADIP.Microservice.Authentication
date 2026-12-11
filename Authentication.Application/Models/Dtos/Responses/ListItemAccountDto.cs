using System;
using System.Collections.Generic;
using System.Text;

namespace Authentication.Application.Models.Dtos.Responses
{
    public record ListItemAccountDto
    {
        public long Index { get; set; }
        public AccountBasicDto Account { get; init; }
        public string Role { get; set; }
    }
}
