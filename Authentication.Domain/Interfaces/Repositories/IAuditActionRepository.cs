using Authentication.Domain.Models.Entities.CodesTable;
using System;
using System.Collections.Generic;
using System.Text;

namespace Authentication.Domain.Interfaces.Repositories
{
    public interface IAuditActionRepository :
        IBaseEntityRepository<AuditAction, Guid>,
        ICodesTableRepository<Guid>
    {
        IEnumerable<string> GetAffectedFields(string tableName);
    }
}
