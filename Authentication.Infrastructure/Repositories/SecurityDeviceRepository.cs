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
    public class SecurityDeviceRepository :
        BaseEntityRepository<SecurityDevice, Guid>,
        ISecurityDeviceRepository
    {
        public SecurityDeviceRepository(AuthenticationDbContext dbContext) : 
            base(dbContext, static ctx => ctx.SecurityDevices)
        {
        }

        public override async Task CreateAsync(SecurityDevice securityDevice, CancellationToken cancellationToken) =>
            await CreateAsync(securityDevice, Message.Error.SECURITYDEVICE_EXIST, cancellationToken);

        public async Task<SecurityDevice?> GetByIpAndNameAsync(
            string ipAddress, 
            string deviceName,
            string geolocation,
            CancellationToken cancellationToken,
            bool isUntrack = false)
        {
            var entity = isUntrack ? Entity.Untracked : Entity.Source;
            return await entity.FirstOrDefaultAsync(d => 
                d.IpAddress == ipAddress 
                && d.DeviceName == deviceName
                && d.Geolocation == geolocation
                , cancellationToken);
        }

        public override async Task<bool> IsExistAsync(SecurityDevice entity, CancellationToken cancellationToken)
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
