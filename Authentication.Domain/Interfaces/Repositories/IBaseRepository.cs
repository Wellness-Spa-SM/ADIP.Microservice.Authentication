using Authentication.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Authentication.Domain.Interfaces.Repositories
{
    public interface IBaseRepository<TEntity, TId>
    {
        Task CreateAsync(TEntity entity, CancellationToken cancellationToken);
        Task<bool> IsExistAsync(TEntity entity, CancellationToken cancellationToken);
        Task<TEntity?> GetByIdAsync(TId id, CancellationToken cancellationToken);
    }
}
