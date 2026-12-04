using Authentication.Common;
using Authentication.Common.Constants.Enums;
using Authentication.Domain.Interfaces;
using Authentication.Domain.Interfaces.Repositories;
using Authentication.Domain.Models.Complex;
using Authentication.Infrastructure.Helpers;

namespace Authentication.Infrastructure.Handlers
{
    public class AuditManager(
        IMasterRepository masterRepository,
        IAuditEventRepository auditEventRepository,
        ISecurityDeviceRepository securityDeviceRepository,
        IAuditActionRepository auditActionRepository
    ) : IAuditManager
    {
        public async Task WriteAsync(AuditWriteInfo data, CancellationToken cancellationToken)
        {
            string code = Utils.EnumToCode<AuditActionType>(data.ActionType);
            var affectedFields = auditActionRepository.GetAffectedFields(data.AuditPrimaryDetails.TableName);
            
            var securityDevice = await securityDeviceRepository.GetByIpAndNameAsync(
                data.SecurityDeviceDetails.IpAddress,
                data.SecurityDeviceDetails.DeviceName,
                data.SecurityDeviceDetails.Geolocation,
                cancellationToken);

            if (securityDevice is null)
            {
                securityDevice = AuditEventHelper.ToSecurityDevice(data.SecurityDeviceDetails);
                await securityDeviceRepository.CreateAsync(securityDevice, cancellationToken);
                await masterRepository.SaveAsync(cancellationToken);
            }

            var auditActionId = await auditActionRepository.GetIdByCode(code, cancellationToken);
            var auditEvent = AuditEventHelper.ToAuditEvent(
                data.AuditPrimaryDetails, 
                auditActionId, 
                securityDevice.Id,
                affectedFields);
            await auditEventRepository.CreateAsync(auditEvent, cancellationToken);
            await masterRepository.SaveAsync(cancellationToken);
        }
    }
}
