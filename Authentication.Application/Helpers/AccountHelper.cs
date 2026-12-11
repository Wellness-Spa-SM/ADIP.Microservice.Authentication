using Authentication.Application.Models.Dtos;
using Authentication.Application.Models.Dtos.Responses;
using Authentication.Application.Services.Interfaces;
using Authentication.Domain.Models.Entities;
using Authentication.Domain.Models.Entities.CodesTable;
using System;
using System.Collections.Generic;
using System.Text;
using TM.Common.Utils;
namespace Authentication.Application.Helpers
{
    internal class AccountHelper
    {
        internal static Account ToAccount(CreateAccountDto data)
        {
            return new Account()
            {
                OpenId = Security.Sanitize(data.OpenId),
                FirstName = Security.Sanitize(data.FirstName),
                LastName = Security.Sanitize(data.LastName),
                UserName = Security.Sanitize(data.Username),
                Email = data.Email.ToLower().Trim(),
            };
        }

        internal static SearchedAccountDto ToSearchedAccount(
            Account account, 
            Role role,
            ISecurityService securityService)
        {
            return new SearchedAccountDto()
            {
                Account = ToAccountBasic(account, securityService),
                Role = ToRoleDto(role)
            };
        }


        internal static ListItemAccountDto ToListItemAccount(
            long index,
            Account account, 
            Role role, 
            ISecurityService securityService,
            Guid? sessionId = null)
        {
            return new ListItemAccountDto()
            {
                Index = index,
                Account = ToAccountBasic(account, securityService),
                Role = role.Name,
            };
        }

        internal static AccountBasicDto ToAccountBasic(Account account, ISecurityService securityService)
        {
            return new AccountBasicDto()
            {
                Id = securityService.EncodeString(account.Id, "ACC"),
                OpenId = Security.Sanitize(account.OpenId),
                FirstName = Security.Sanitize(account.FirstName),
                LastName = Security.Sanitize(account.LastName),
                Username = Security.Sanitize(account.UserName),
                Email = account.Email?.ToLower()?.Trim(),
            };
        }

        internal static RoleDto ToRoleDto(Role role)
        {
            return new RoleDto()
            {
                Type = role.RoleType,
                Name = role.Name
            };
        }
    }
}
