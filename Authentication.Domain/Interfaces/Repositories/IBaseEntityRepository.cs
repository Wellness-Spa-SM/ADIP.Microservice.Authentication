using System;
using System.Collections.Generic;
using System.Text;

namespace Authentication.Domain.Interfaces.Repositories
{
    public interface IBaseEntityRepository<TEntity, TId> where TEntity : class
    {
        Task CreateAsync(TEntity data, string notFoundMessage, CancellationToken cancellationToken);
        Task CreateAsync(TEntity entity, CancellationToken cancellationToken);
        Task<TEntity?> GetByIdAsync(TId id, CancellationToken cancellationToken);
        Task<bool> IsExistAsync(TEntity entity, CancellationToken cancellationToken);
    }
}
