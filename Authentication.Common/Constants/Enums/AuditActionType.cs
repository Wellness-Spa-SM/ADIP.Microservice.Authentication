using System;
using System.Collections.Generic;
using System.Text;

namespace Authentication.Common.Constants.Enums
{
    /// <summary>
    /// 
    /// </summary>
    public enum AuditActionType
    {
        Access = 200,
        Create = 201,
        Read = 202,
        Update = 203,
        Delete = 204,
        Unknown = 999,
    }
}
