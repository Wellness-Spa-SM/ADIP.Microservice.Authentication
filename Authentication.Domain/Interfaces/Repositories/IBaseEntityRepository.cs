using System;
using System.Collections.Generic;
using System.Text;

namespace Authentication.Domain.Interfaces.Repositories
{
    public interface IBaseEntityRepository<TEntity, TId> where TEntity : class
    {
        Task CreateAsync(
            TEntity data,
            string notFoundMessage,
            CancellationToken cancellationToken);

        Task<TEntity?> GetByIdAsync(TId id, CancellationToken cancellationToken);
    }
}
