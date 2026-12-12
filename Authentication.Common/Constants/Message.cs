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
            public const string ACCOUNTS_EMPTY = "There are no accounts found in the database.";
            public const string ACCOUNTSROLES_EMPTY = "There are no accounts and roles relationship found in the database.";
            public const string ACCOUNT_NO_ROLES = "Account has no roles assigned";
            public const string INVALID_ACCOUNT_ID = "Invalid Account ID Format.";

            public const string ROLES_EMPTY = "There are no roles found in the database.";
            public const string ROLE_NOT_FOUND = "Role not found";
            public const string INVALID_CREDENTIALS = "Username and Password don't match";
        }
        public static class Success
        {
            public const string ALL_ACCOUNT_FETCHED = "Fetched all accounts successfully";
            public const string ACCOUNT_FOUND = "Account found successfully";
            public const string ACCOUNT_SIGNEDIN = "Account is valid and has been signed in";
            public const string ACCOUNT_CREATED = "Account created successfully";
            public const string ACCOUNT_PASSWORD_UPDATED_UNSECURE = "Account password updated successfully in unsecure way";
            public const string ACCOUNT_PASSWORD_UPDATED = "Account password updated successfully";
        }
    }
}
