using Authentication.Common.Constants;
using Authentication.Domain.Interfaces;
using Authentication.Domain.Interfaces.Repositories;
using Authentication.Domain.Models.Entities;
using Authentication.Infrastructure.Contexts;
using Authentication.Infrastructure.Handlers;
using Microsoft.EntityFrameworkCore;
using TM.Common.EntityFrameworkCore.Models.DataAccessObjects;
using TM.Common.Utils;

namespace Authentication.Infrastructure.Repositories
{
    public abstract class BaseEntityRepository<TEntity, TId> :
        IBaseEntityRepository<TEntity, TId>
        where TEntity : class
    {
        protected Entity<TEntity> Entity { get; private set; }
        protected readonly IAuditManager auditManager;
        public BaseEntityRepository(
            AuthenticationDbContext dbContext,
            IAuditManager auditManager,
            Func<AuthenticationDbContext, Entity<TEntity>> tableExpression)
        {
            Entity = tableExpression.Invoke(dbContext);
            this.auditManager = auditManager;
        }

        public abstract Task<bool> IsExistAsync(TEntity entity, CancellationToken cancellationToken);
        public abstract Task CreateAsync(TEntity entity, CancellationToken cancellationToken);

        public async Task CreateAsync(
            TEntity data, 
            string notFoundMessage,
            CancellationToken cancellationToken)
        {
            bool isExist = await IsExistAsync(data, cancellationToken);
            Guard.ThrowInvalidOperationIf(isExist, notFoundMessage);
            await Entity.Source.AddAsync(data, cancellationToken);
            
            await auditManager.WriteAsync(new AuditWriteInfo
            {
                ActionType = AuditActionType.Create,
                AuditPrimaryDetails = new AuditPrimaryDetails
                {
                    TableName = Entity.Metadata.GetTableName(),
                    RowId = data.GetType().GetProperty("Id")?.GetValue(data)?.ToString() ?? string.Empty,
                    AccountId = "System" // Replace with actual account ID if available
                },
                SecurityDeviceDetails = new SecurityDeviceDetails
                {
                    DeviceId = "System", // Replace with actual device ID if available
                    DeviceType = "System" // Replace with actual device type if available
                }
            }, cancellationToken);
        }

        public async Task<TEntity?> GetByIdAsync(TId id, CancellationToken cancellationToken) => 
            await Entity.Source.FindAsync(id, cancellationToken);
    }
}
