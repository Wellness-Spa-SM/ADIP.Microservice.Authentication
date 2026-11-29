using Authentication.Domain.Interfaces.Repositories;
using Authentication.Domain.Models.Entities;
using Authentication.Infrastructure.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Authentication.Infrastructure.Repositories
{
    public class DeviceRepository(AuthenticationDbContext dbContext) : IDeviceRepository
    {
        public async Task CreateAsync(SecurityDevice securityDevice, CancellationToken cancellationToken)
        {
            await dbContext.SecurityDevices.Source.AddAsync(securityDevice, cancellationToken);
        }

        public Task GetByIpAndNameAsync(string ipAddress, string deviceName, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
