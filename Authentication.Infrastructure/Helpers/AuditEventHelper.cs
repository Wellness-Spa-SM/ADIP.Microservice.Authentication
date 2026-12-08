using Authentication.Common.Constants;
using Types = Authentication.Common.Constants.Enums;
using Authentication.Domain.Models.Complex;
using Authentication.Domain.Models.Entities;
using Authentication.Domain.Models.Entities.CodesTable;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using TM.Common.Utils;
using Authentication.Common;
namespace Authentication.Infrastructure.Helpers
{
    internal class AuditEventHelper
    {
        internal static SecurityDevice ToSecurityDevice(SecurityDeviceDetails data, Guid? id = null, bool shouldSanitize = true)
        {
            return new()
            {
                Id = id ?? Guid.NewGuid(),
                DeviceName = shouldSanitize ? Security.Sanitize(data.DeviceName) : data.DeviceName,
                IpAddress = shouldSanitize ? Security.Sanitize(data.IpAddress) : data.IpAddress,
                Geolocation = shouldSanitize ? Security.Sanitize(data.Geolocation) : data.Geolocation,
                UserAgent = shouldSanitize ? Security.Sanitize(data.UserAgent) : data.UserAgent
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
                AffectedColumns = JsonConvert.SerializeObject(affectedFields),
                ActionId = auditActionId,
                ActedBy = Security.Sanitize(data.AccountId),
                ActedDeviceId = securityDeviceId,
                DateTimeActed = DateTime.UtcNow,
                CorrelationId = Guid.NewGuid().ToString(),
                SessionId = Guid.NewGuid().ToString()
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
            Types.AuditActionType actionType = Types.AuditActionType.Create)
        {
            return new()
            {
                AuditPrimaryDetails = new()
                {
                    AccountId = accountId,
                    TableName = tableName,
                    RowId = rowId,
                },
                SecurityDeviceDetails = new()
                {
                    Geolocation = Security.Sanitize(geolocation),
                    IpAddress = Security.Sanitize(ipAddress),
                    DeviceName = Security.Sanitize(deviceName),
                    UserAgent = Security.Sanitize(userAgent)
                },
                ActionType = actionType
            };
        }


        internal static AuditWriteInfo ToAuditWriteInfo(
            string tableName,
            string rowId,
            SecurityDeviceDetails securityDeviceDetails,
            string accountId = "",
            Types.AuditActionType actionType = Types.AuditActionType.Create)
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


        internal static AuditAction ToAuditAction(
            Types.AuditActionType code,
            string title,
            Guid? id = null,
            string creator = StaticDetail.DOMAIN_SYSTEM,
            int priority = StaticDetail.PRIORITY_DEFAULT
        )
        {
            return new AuditAction
            {
                Id = id ?? Guid.NewGuid(),
                Code = ((int)code).ToString(),
                Title = title,
                Priority = priority,
                CreatedBy = creator,
                DateTimeCreated = DateTime.Now,
                ModifiedBy = creator,
                DateTimeModified = DateTime.Now,
                IsActive = true,
            };
        }
    }
}
