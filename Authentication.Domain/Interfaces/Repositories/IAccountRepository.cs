using Authentication.Common.Constants.Enums;
using Authentication.Domain.Models.Complex;
using Authentication.Domain.Models.Entities;
using Authentication.Domain.Models.Entities.CodesTable;
using System;
using System.Collections.Generic;
using System.Text;
using TM.Common.EntityFrameworkCore.Models.Complex;

namespace Authentication.Domain.Interfaces.Repositories
{
    public interface IAccountRepository
    {
        Task CreateAsync(
            Account account,
            string password,
            SecurityDeviceDetails securityDeviceDetails,
            CancellationToken cancellationToken);
        Task<Account?> FindByNames(string firstName, string lastName, string username, CancellationToken cancellationToken);
        Task AssignRole(Account account, RoleType roleType);
        Task AssignRole(Account account, RoleType roleType, IEnumerable<Role> roles);
        Task AssignRole(Account account, string roleName);

        Task<Account> SignInAsync(
            string username, 
            string plaintextPassword,
            SecurityDeviceDetails securityDeviceDetails,
            CancellationToken cancellationToken);
    }
}
