using Authentication.Domain.Interfaces.Repositories;
using Authentication.Domain.Models.Entities;
using Authentication.Infrastructure.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Authentication.Infrastructure.Repositories
{
    public class AuditEventRepository(AuthenticationDbContext dbContext) : IAuditEventRepository
    {
        public async Task Create(AuditEvent auditEvent, CancellationToken cancellationToken) => 
            await dbContext.AddAsync(auditEvent, cancellationToken);
    }
}
