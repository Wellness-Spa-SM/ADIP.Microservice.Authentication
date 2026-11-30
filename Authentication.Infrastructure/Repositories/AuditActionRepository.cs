using Authentication.Common.Constants;
using Authentication.Domain.Interfaces.Repositories;
using Authentication.Domain.Models.Entities;
using Authentication.Domain.Models.Entities.CodesTable;
using Authentication.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TM.Common.EntityFrameworkCore.Models.DataAccessObjects;
using TM.Common.Utils;

namespace Authentication.Infrastructure.Repositories
{
    public class AuditActionRepository : 
        BaseEntityRepository<AuditAction, Guid>,
        IAuditActionRepository
    {
        public AuditActionRepository(
            AuthenticationDbContext dbContext,
            IBaseRepository<AuditAction, Guid> baseRepository) :
            base(dbContext, baseRepository, static ctx => ctx.AuditActions)
        {
        }

        public async Task CreateAsync(AuditAction entity, CancellationToken cancellationToken) =>
            await CreateAsync(entity, Message.Error.AUDITACTION_EXIST, cancellationToken);

        public async Task<string> GetCodeById(Guid id, CancellationToken cancellationToken)
        {
            var row = await base.GetByIdAsync(id, cancellationToken);
            Guard.AgainstNull(row, Message.Error.AUDITACTION_EXIST);

            return row.Code;
        }

        public async Task<Guid> GetIdByCode(string code, CancellationToken cancellationToken)
        {
            var row = await Entity.Untracked.FirstOrDefaultAsync(d => d.Code == code, cancellationToken);
            Guard.AgainstNull(row, Message.Error.AUDITACTION_EXIST);

            return row.Id;
        }

        public async Task<bool> IsExistAsync(AuditAction entity, CancellationToken cancellationToken)
        {
            return await Entity.Untracked
                .Where(d =>
                    d.Code == entity.Code
                    && d.Title == entity.Title)
                .AnyAsync(cancellationToken);
        }
    }
}
