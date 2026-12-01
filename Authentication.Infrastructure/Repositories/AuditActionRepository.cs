using Authentication.Common.Constants;
using Authentication.Domain.Interfaces;
using Authentication.Domain.Interfaces.Repositories;
using Authentication.Domain.Models.Entities;
using Authentication.Domain.Models.Entities.CodesTable;
using Authentication.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Polly;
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
        private readonly ChangeTracker changeTracker;

        public AuditActionRepository(
            AuthenticationDbContext dbContext,
            IAuditManager auditManager) :
            base(dbContext, auditManager, static ctx => ctx.AuditActions)
        {
            changeTracker = dbContext.ChangeTracker;
        }

        public override async Task CreateAsync(AuditAction entity, CancellationToken cancellationToken) =>
            await CreateAsync(entity, Message.Error.AUDITACTION_EXIST, cancellationToken);

        public IEnumerable<string> GetAffectedFields(string tableName)
        {
            return changeTracker.Entries()
                .Where(e =>
                    e.Metadata.GetTableName() == tableName &&
                    e.State == EntityState.Modified)
                .SelectMany(e =>
                    e.Properties
                        .Where(p => p.IsModified)
                        .Select(p => p.Metadata.Name))
                .Distinct()
                .ToList();
        }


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

        public override async Task<bool> IsExistAsync(AuditAction entity, CancellationToken cancellationToken)
        {
            return await Entity.Untracked
                .Where(d =>
                    d.Code == entity.Code
                    && d.Title == entity.Title)
                .AnyAsync(cancellationToken);
        }
    }
}
