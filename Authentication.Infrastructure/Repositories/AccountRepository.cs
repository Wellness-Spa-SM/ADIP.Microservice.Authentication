using Authentication.Common.Constants;
using Authentication.Common.Constants.Enums;
using Authentication.Domain.Interfaces;
using Authentication.Domain.Interfaces.Repositories;
using Authentication.Domain.Models.Complex;
using Authentication.Domain.Models.Entities;
using Authentication.Domain.Models.Entities.CodesTable;
using Authentication.Infrastructure.Contexts;
using Authentication.Infrastructure.Helpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TM.Common.Utils;

namespace Authentication.Infrastructure.Repositories
{
    internal class AccountRepository(
        AuthenticationDbContext dbContext, 
        UserManager<Account> userManager,
        IAuditManager auditManager,
        IPasswordHasher<Account> passwordHasher
    ) : IAccountRepository
    {

        public async Task CreateAsync(
            Account account, 
            string password,
            SecurityDeviceDetails securityDeviceDetails,
            CancellationToken cancellationToken)
        {
            account.PasswordHash = null;
            var result = await userManager.CreateAsync(account, password);
            Guard.ThrowInvalidOperationIf(!result.Succeeded, result.Errors.Select(e => e.Description).FirstOrDefault());

            var auditInfo = AuditEventHelper.ToAuditWriteInfo(
                    tableName: nameof(Account),
                    rowId: account.Id,
                    securityDeviceDetails: securityDeviceDetails,
                    accountId: StaticDetail.DOMAIN_SYSTEM);

            await auditManager.WriteAsync(auditInfo, CancellationToken.None);
        }

        public async Task<Account?> FindByNames(string firstName, string lastName, string username, CancellationToken cancellationToken) => 
            await dbContext.Accounts.Untracked.FirstOrDefaultAsync(a => 
                a.FirstName.ToLower() == firstName.ToLower()
                && a.LastName.ToLower() == lastName.ToLower()
                && a.NormalizedUserName == username.ToUpper()
            );

        public async Task AssignRole(Account account, RoleType roleType)
        {
            var role = await dbContext.Roles.Untracked.FirstOrDefaultAsync(r => r.RoleType == roleType);
            Guard.AgainstNull(role, Message.Error.ROLE_NOT_FOUND);
            await userManager.AddToRoleAsync(account, role.Name);
        }

        public async Task AssignRole(Account account, RoleType roleType, IEnumerable<Role> roles)
        {
            var role = roles.FirstOrDefault(r => r.RoleType == roleType);
            Guard.AgainstNull(role, Message.Error.ROLE_NOT_FOUND);
            await userManager.AddToRoleAsync(account, role.Name);
        }

        public async Task AssignRole(Account account, string roleName) => 
            await userManager.AddToRoleAsync(account, roleName);
    }
}
