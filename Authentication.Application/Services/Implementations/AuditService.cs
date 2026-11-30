using Authentication.Application.Helpers;
using Authentication.Application.Models.Dtos;
using Authentication.Application.Services.Interfaces;
using Authentication.Common;
using Authentication.Common.Constants.Enums;
using Authentication.Domain.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Authentication.Application.Services.Implementations
{
    public class AuditService(
        IMasterRepository masterRepository,
        IAuditEventRepository auditEventRepository,
        ISecurityDeviceRepository securityDeviceRepository,
        IAuditActionRepository auditActionRepository
    ) : IAuditService
    {
        public async Task CreateAsync(CreateAuditInfoDto data, CancellationToken cancellationToken)
        {
            var securityDevice = AuditEventHelper.ToSecurityDevice(data.SecurityDeviceDetails);
            await securityDeviceRepository.CreateAsync(securityDevice, cancellationToken);
            await masterRepository.SaveAsync(cancellationToken);

            string code = Utils.EnumToCode<AuditActionType>(data.ActionType);
            var auditActionId = await auditActionRepository.GetIdByCode(code, cancellationToken);
            var auditEvent = AuditEventHelper.ToAuditEvent(data.AuditPrimaryDetails, auditActionId, securityDevice.Id);
            await auditEventRepository.CreateAsync(auditEvent, cancellationToken);
            await masterRepository.SaveAsync(cancellationToken);
        }
    }
}
