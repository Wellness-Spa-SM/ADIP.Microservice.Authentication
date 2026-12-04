using Authentication.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Authentication.Domain.Interfaces.Repositories
{
    public interface ISecurityDeviceRepository : IBaseEntityRepository<SecurityDevice, Guid>
    {
        Task<SecurityDevice?> GetByIpAndNameAsync(
            string ipAddress,
            string deviceName,
            string geolocation,
            CancellationToken cancellationToken,
            bool isUntrack = false);
    }
}
