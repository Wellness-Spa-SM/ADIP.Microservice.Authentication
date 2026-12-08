using Authentication.Common;
using Authentication.Common.Constants.Enums;
using Authentication.Domain.Interfaces;
using Authentication.Domain.Interfaces.Repositories;
using Authentication.Domain.Models.Complex;
using Authentication.Infrastructure.Helpers;
using static System.Runtime.InteropServices.JavaScript.JSType;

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
            var affectedFields = await GetAffectedFilesAsync(data.AuditPrimaryDetails.TableName, data.ActionType);
            
            var securityDevice = await securityDeviceRepository.GetByIpAndNameAsync(
                data.SecurityDeviceDetails.IpAddress,
                data.SecurityDeviceDetails.DeviceName,
                data.SecurityDeviceDetails.Geolocation,
                cancellationToken);

            if (securityDevice is null)
            {
                securityDevice = AuditEventHelper.ToSecurityDevice(data.SecurityDeviceDetails, shouldSanitize: false);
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

        private async Task<IEnumerable<string>> GetAffectedFilesAsync(string tableName, AuditActionType auditActionType)
        {
            bool isCreateOrDelete = auditActionType == AuditActionType.Create || auditActionType == AuditActionType.Delete;
            return isCreateOrDelete ? ["ALL"] : auditActionRepository.GetAffectedFields(tableName);
        }
    }
}
