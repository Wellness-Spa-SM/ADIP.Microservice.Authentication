using Authentication.Common.Constants;
using Authentication.Domain.Interfaces.Repositories;
using Authentication.Domain.Models.Entities;
using Authentication.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using TM.Common.EntityFrameworkCore.Models.DataAccessObjects;
using TM.Common.Utils;

namespace Authentication.Infrastructure.Repositories
{
    public class DeviceRepository :
        BaseEntityRepository<SecurityDevice, Guid>,
        ISecurityDeviceRepository
    {
        public DeviceRepository(
            AuthenticationDbContext dbContext, 
            IBaseRepository<SecurityDevice, Guid> baseRepository) : 
            base(dbContext, baseRepository, static ctx => ctx.SecurityDevices)
        {
        }

        public async Task CreateAsync(SecurityDevice securityDevice, CancellationToken cancellationToken) =>
            await CreateAsync(securityDevice, Message.Error.SECURITYDEVICE_EXIST, cancellationToken);

        public async Task<SecurityDevice?> GetByIpAndNameAsync(
            string ipAddress, 
            string deviceName, 
            CancellationToken cancellationToken,
            bool isUntrack = false)
        {
            var entity = isUntrack ? Entity.Untracked : Entity.Source;
            return await entity.FirstOrDefaultAsync(
                d => d.IpAddress == ipAddress && d.DeviceName == deviceName, cancellationToken);
        }

        public async Task<bool> IsExistAsync(
            SecurityDevice entity, 
            CancellationToken cancellationToken)
        {
            return await Entity.Untracked
                .Where(d => 
                    d.IpAddress == entity.IpAddress 
                    && d.DeviceName == entity.DeviceName
                    && d.Geolocation == entity.Geolocation)
                .AnyAsync(cancellationToken);
        }
    }
}
