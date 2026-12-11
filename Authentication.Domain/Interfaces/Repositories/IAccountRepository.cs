using Authentication.Common.Constants.Enums;
using Authentication.Domain.Models.Complex;
using Authentication.Domain.Models.Entities;
using Authentication.Domain.Models.Entities.CodesTable;
using Microsoft.AspNetCore.Identity;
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
        Task<Account?> FindById(string id, CancellationToken cancellationToken);
        Task<IReadOnlyList<Account>> GetAllAcounts(CancellationToken cancellationToken);
        Task<IReadOnlyList<IdentityUserRole<string>>> GetAllAcountRoles(CancellationToken cancellationToken);
        Task<IReadOnlyList<Role>> GetAllRoles(CancellationToken cancellationToken);

        Task<Role?> FindRoleByCode(RoleType roleType);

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
