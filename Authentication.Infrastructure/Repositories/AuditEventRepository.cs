using Authentication.Common.Constants;
using Authentication.Domain.Interfaces.Repositories;
using Authentication.Domain.Models.Entities;
using Authentication.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using TM.Common.EntityFrameworkCore.Models.DataAccessObjects;
using TM.Common.Utils;

namespace Authentication.Infrastructure.Repositories
{
    public class AuditEventRepository : 
        BaseEntityRepository<AuditEvent, long>,
        IAuditEventRepository
    {
        protected AuditEventRepository(
            AuthenticationDbContext dbContext, 
            IBaseRepository<AuditEvent, long> baseRepository) : 
            base(dbContext, baseRepository, static ctx => ctx.AuditEvents)
        {
        }

        public async Task CreateAsync(AuditEvent entity, CancellationToken cancellationToken) =>
            await CreateAsync(entity, Message.Error.AUDITEVENT_EXIST, cancellationToken);

        public async Task<bool> IsExistAsync(AuditEvent auditEvent, CancellationToken cancellationToken)
        {
            return await Entity.Untracked
                .Where(d =>
                    d.ActedBy == auditEvent.ActedBy
                    && d.ActedDeviceId == auditEvent.ActedDeviceId
                    && d.CorrelationId == auditEvent.CorrelationId
                    && d.TableName == auditEvent.TableName
                    && d.RowId == auditEvent.RowId
                    && d.DateTimeActed == auditEvent.DateTimeActed
                )
                .AnyAsync(cancellationToken);
        }
    }
}
