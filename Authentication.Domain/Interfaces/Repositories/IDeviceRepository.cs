using Authentication.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Authentication.Domain.Interfaces.Repositories
{
    public interface IDeviceRepository
    {
        Task CreateAsync(SecurityDevice securityDevice, CancellationToken cancellationToken);
        Task GetByIpAndNameAsync(string ipAddress, string deviceName, CancellationToken cancellationToken);
    }
}
