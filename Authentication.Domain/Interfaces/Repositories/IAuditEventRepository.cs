using Authentication.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using TM.Common.EntityFrameworkCore.Models.DataAccessObjects;

namespace Authentication.Domain.Interfaces.Repositories
{
    public interface IAuditEventRepository : IBaseEntityRepository<AuditEvent, long>
    {
    }
}
