using System;
using System.Collections.Generic;
using System.Text;

namespace Authentication.Common.Constants
{
    public static class Message
    {
        public static class Error
        {
            public const string AUDITACTION_EXIST = "Audit Action already exist";
            public const string AUDITEVENT_EXIST = "Audit Event already exist";
            public const string SECURITYDEVICE_EXIST = "Device already exist";
            public const string ACCOUNT_NOT_FOUND = "Account not found";
            public const string ROLE_NOT_FOUND = "Role not found";
            public const string INVALID_CREDENTIALS = "Username and Password don't match";
        }
        public static class Success
        {
            public const string ACCOUNT_CREATED = "Account created successfully";
            public const string ACCOUNT_PASSWORD_UPDATED_UNSECURE = "Account password updated successfully in unsecure way";
            public const string ACCOUNT_PASSWORD_UPDATED = "Account password updated successfully";
        }
    }
}
