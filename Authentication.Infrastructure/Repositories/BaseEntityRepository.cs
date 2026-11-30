using Authentication.Common.Constants;
using Authentication.Domain.Interfaces.Repositories;
using Authentication.Domain.Models.Entities;
using Authentication.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using TM.Common.EntityFrameworkCore.Models.DataAccessObjects;
using TM.Common.Utils;

namespace Authentication.Infrastructure.Repositories
{
    public class BaseEntityRepository<TEntity, TId> :
        IBaseEntityRepository<TEntity, TId>
        where TEntity : class
    {
        private readonly IBaseRepository<TEntity, TId> baseRepository;
        protected Entity<TEntity> Entity { get; private set; }

        protected BaseEntityRepository(
            AuthenticationDbContext dbContext,
            IBaseRepository<TEntity, TId> baseRepository,
            Func<AuthenticationDbContext, Entity<TEntity>> tableExpression)
        {
            this.baseRepository = baseRepository;
            Entity = tableExpression.Invoke(dbContext);
        }

        public async Task CreateAsync(
            TEntity data, 
            string notFoundMessage,
            CancellationToken cancellationToken)
        {
            bool isExist = await baseRepository.IsExistAsync(data, cancellationToken);
            Guard.ThrowInvalidOperationIf(isExist, notFoundMessage);

            await Entity.Source.AddAsync(data, cancellationToken);
        }

        public async Task<TEntity?> GetByIdAsync(TId id, CancellationToken cancellationToken) => 
            await Entity.Source.FindAsync(id, cancellationToken);
    }
}
