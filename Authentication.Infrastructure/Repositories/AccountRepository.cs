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
        SignInManager<Account> signInManager,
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

        public async Task<Account> SignInAsync(
            string username, 
            string plaintextPassword,
            SecurityDeviceDetails securityDeviceDetails,
            CancellationToken cancellationToken)
        {
            Account? account = null;
            try
            {
                account = await userManager.FindByNameAsync(username);
                Guard.AgainstNull(account, Message.Error.INVALID_CREDENTIALS);

                cancellationToken.ThrowIfCancellationRequested();
                var result = await signInManager.PasswordSignInAsync(account, plaintextPassword, false, false);
                Guard.ThrowInvalidOperationIf(!result.Succeeded, Message.Error.INVALID_CREDENTIALS);

                return account;
            }
            catch
            {
                throw;
            }
            finally
            {
                var auditInfo = AuditEventHelper.ToAuditWriteInfo(
                        tableName: nameof(Account),
                        rowId: account?.Id ?? string.Empty,
                        securityDeviceDetails: securityDeviceDetails,
                        accountId: account?.Id ?? StaticDetail.UNKNOWN_ACTOR,
                        actionType: AuditActionType.Access);
                await auditManager.WriteAsync(auditInfo, CancellationToken.None);
            }
        }

        public async Task<Account?> FindById(string id, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return await userManager.FindByIdAsync(id);
        }

        public async Task<Role?> FindRoleByCode(RoleType roleType) =>
            await dbContext.Roles.Untracked.FirstOrDefaultAsync(r => r.RoleType == roleType);

        public async Task<IReadOnlyList<Account>> GetAllAcounts(CancellationToken cancellationToken) =>
            await dbContext.Accounts.Untracked.ToListAsync(cancellationToken);

        public async Task<IReadOnlyList<IdentityUserRole<string>>> GetAllAcountRoles(CancellationToken cancellationToken) =>
            await dbContext.UserRoles.AsNoTracking().ToListAsync(cancellationToken);

        public async Task<IReadOnlyList<Role>> GetAllRoles(CancellationToken cancellationToken) =>
            await dbContext.Roles.Untracked.ToListAsync(cancellationToken);
    }
}
