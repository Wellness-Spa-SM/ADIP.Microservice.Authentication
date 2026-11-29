using Authentication.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Authentication.Domain.Interfaces.Repositories
{
    public interface IAuditEventRepository
    {
        Task Create(AuditEvent auditEvent, CancellationToken cancellationToken);
    }
}
