using Authentication.Application.Models.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Authentication.Application.Services.Interfaces
{
    public interface IAuditService
    {
        Task CreateAsync(CreateAuditInfoDto data, CancellationToken cancellationToken);
    }
}
