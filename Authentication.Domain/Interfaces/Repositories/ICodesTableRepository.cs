using System;
using System.Collections.Generic;
using System.Text;

namespace Authentication.Domain.Interfaces.Repositories
{
    public interface ICodesTableRepository<TId>
    {
        Task<TId> GetIdByCode(string code, CancellationToken cancellationToken);
        Task<string> GetCodeById(TId id, CancellationToken cancellationToken);
    }
}
