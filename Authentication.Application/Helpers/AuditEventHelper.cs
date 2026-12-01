using Authentication.Application.Models.Dtos;
using Authentication.Common.Constants;
using Authentication.Common.Constants.Enums;
using Authentication.Domain.Models.Complex;
using Authentication.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;
using TM.Common.Utils;

namespace Authentication.Application.Helpers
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
                Geolocation = Security.Sanitize(data.Geolocation)
            };
        }

        internal static AuditEvent ToAuditEvent(
            AuditPrimaryDetails data, 
            Guid auditActionId,
            Guid securityDeviceId, 
            long? id = null)
        {
            return new()
            {
                TableName = Security.Sanitize(data.TableName),
                RowId = Security.Sanitize(data.RowId),
                ActionId = auditActionId,
                ActedBy = Security.Sanitize(data.AccountId),
                ActedDeviceId = securityDeviceId,
                DateTimeActed = DateTime.UtcNow,
                CorrelationId = Guid.NewGuid().ToString()
            };
        }

        internal static CreateAuditInfoDto ToCreateAuditInfo(
            string tableName, 
            string rowId,
            string ipAddress,
            string geolocation = StaticDetail.UNKNWON_GEOLOCATION,
            string deviceName = StaticDetail.UNKNWON_DEVICE,
            string accountId = "",
            AuditActionType? actionType = AuditActionType.Create)
        {
            return new ()
            {
                AuditPrimaryDetails = new()
                {
                    AccountId = accountId,
                    TableName = nameof(Account),
                    RowId = rowId,
                    CorrelationId = Guid.NewGuid().ToString()
                },
                SecurityDeviceDetails = new()
                {
                    Geolocation = geolocation,
                    IpAddress = ipAddress,
                    DeviceName = deviceName
                },
                ActionType = AuditActionType.Create
            };
        }
    }
}
