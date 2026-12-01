using Authentication.Common.Constants;
using Authentication.Common.Constants.Enums;
using Authentication.Domain.Models.Complex;
using Authentication.Domain.Models.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using TM.Common.Utils;

namespace Authentication.Infrastructure.Helpers
{
    internal class AuditEventHelper
    {
        internal static SecurityDevice ToSecurityDevice(SecurityDeviceDetails data, Guid? id = null)
        {
            return new()
            {
                Id = id ?? Guid.NewGuid(),
                DeviceName = Security.Sanitize(data.DeviceName),
                IpAddress = Security.Sanitize(data.IpAddress),
                Geolocation = Security.Sanitize(data.Geolocation),
                UserAgent = Security.Sanitize(data.UserAgent)
            };
        }

        internal static AuditEvent ToAuditEvent(
            AuditPrimaryDetails data,
            Guid auditActionId,
            Guid securityDeviceId,
            IEnumerable<string> affectedFields,
            long? id = null)
        {
            return new()
            {
                TableName = Security.Sanitize(data.TableName),
                RowId = Security.Sanitize(data.RowId),
                AffectedColumns = JsonConvert.ToString(affectedFields),
                ActionId = auditActionId,
                ActedBy = Security.Sanitize(data.AccountId),
                ActedDeviceId = securityDeviceId,
                DateTimeActed = DateTime.UtcNow,
                CorrelationId = Guid.NewGuid().ToString()
            };
        }

        internal static AuditWriteInfo ToAuditWriteInfo(
            string tableName,
            string rowId,
            string ipAddress,
            string geolocation = StaticDetail.UNKNOWN_GEOLOCATION,
            string deviceName = StaticDetail.UNKNOWN_DEVICE,
            string userAgent = StaticDetail.UNKNOWN_USER_AGENT,
            string accountId = "",
            AuditActionType? actionType = AuditActionType.Create)
        {
            return new()
            {
                AuditPrimaryDetails = new()
                {
                    AccountId = accountId,
                    TableName = tableName,
                    RowId = rowId,
                    CorrelationId = Guid.NewGuid().ToString(),
                },
                SecurityDeviceDetails = new()
                {
                    Geolocation = geolocation,
                    IpAddress = ipAddress,
                    DeviceName = deviceName,
                    UserAgent = userAgent
                },
                ActionType = AuditActionType.Create
            };
        }


        internal static AuditWriteInfo ToAuditWriteInfo(
            string tableName,
            string rowId,
            SecurityDeviceDetails securityDeviceDetails,
            string accountId = "",
            AuditActionType? actionType = AuditActionType.Create)
        {
            return ToAuditWriteInfo(
                tableName,
                rowId,
                securityDeviceDetails.IpAddress,
                securityDeviceDetails.Geolocation,
                securityDeviceDetails.DeviceName,
                securityDeviceDetails.UserAgent,
                accountId,
                actionType);
        }
    }
}
