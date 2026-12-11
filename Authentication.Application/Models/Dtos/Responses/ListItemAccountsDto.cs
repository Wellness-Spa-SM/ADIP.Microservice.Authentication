using System;
using System.Collections.Generic;
using System.Text;

namespace Authentication.Application.Models.Dtos.Responses
{
    public record ListAccountDto
    {
        public IReadOnlyList<ListItemAccountDto> Accounts { get; set; }
        public long Count { get; set; }
    }
}
