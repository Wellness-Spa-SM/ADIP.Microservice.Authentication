using Authentication.Domain.Interfaces;
using Authentication.Domain.Interfaces.Repositories;
using Authentication.Domain.Models.Complex;
using Authentication.Domain.Models.Entities;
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
        public async Task AddAsync(Account account, string password, CancellationToken cancellationToken)
        {
            var passwordHashed = passwordHasher.HashPassword(account, password);
            account.PasswordHash = passwordHashed;

            await dbContext.Accounts.Source.AddAsync(account, cancellationToken);
        }

        public async Task CreateAsync(
            Account account, 
            string password,
            SecurityDeviceDetails securityDeviceDetails,
            CancellationToken cancellationToken)
        {
            var result = await userManager.CreateAsync(account, password);
            Guard.ThrowInvalidOperationIf(!result.Succeeded, result.Errors.First().Description);

            var auditInfo = AuditEventHelper.ToAuditWriteInfo(
                    tableName: nameof(Account),
                    rowId: account.Id,
                    securityDeviceDetails: securityDeviceDetails,
                    accountId: account.Id);

            await auditManager.WriteAsync(auditInfo, CancellationToken.None);
        }

        public async Task<Account?> FindByNames(string firstName, string lastName, string username, CancellationToken cancellationToken) => 
            await dbContext.Accounts.Untracked.FirstOrDefaultAsync(a => 
                a.FirstName.ToLower() == firstName.ToLower()
                && a.LastName.ToLower() == lastName.ToLower()
                && a.NormalizedUserName == username.ToUpper()
            );
    }
}
