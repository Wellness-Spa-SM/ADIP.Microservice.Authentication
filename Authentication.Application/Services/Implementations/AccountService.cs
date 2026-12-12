using Authentication.Application.Helpers;
using Authentication.Application.Models.Dtos;
using Authentication.Application.Models.Dtos.Responses;
using Authentication.Application.Services.Interfaces;
using Authentication.Common;
using Authentication.Common.Constants;
using Authentication.Domain.Interfaces.Repositories;
using Authentication.Domain.Models.Entities;
using Authentication.Domain.Models.Entities.CodesTable;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Principal;
using TM.Common.EntityFrameworkCore.Models.Complex;
using TM.Common.EntityFrameworkCore.Models.Dtos;
using TM.Common.Utils;


namespace Authentication.Application.Services.Implementations
{
    public class AccountService(
        IAccountRepository accountRepository,
        IUnsecureAccountRepository unsecureAccountRepository,
        IMasterRepository masterRepository,
        ISecurityService securityService,
        UserManager<Account> userManager,
        RoleManager<Role> roleManager) : 
        IAccountService
    {
        public async Task<ResponseDto<TaskResult>> CreateAccount(RequestDto<CreateAccountDto> request, CancellationToken cancellationToken)
        {
            try
            {
                var account = AccountHelper.ToAccount(request.Data);
                await accountRepository.CreateAsync(
                    account, 
                    request.Data.Password, 
                    request.SecurityDeviceDetails, 
                    cancellationToken);

                var result = TaskResult.Success(Message.Success.ACCOUNT_CREATED);
                return ResponseDto<TaskResult>.Ok(result.Message, result);
            }
            catch (Exception ex)
            {
                return ResponseDto<TaskResult>.Bad(ex.Message);
            }
        }

        public async Task<ResponseDto<ListAccountDto>> FindAllAcounts(CancellationToken cancellationToken)
        {
            try
            {
                var accounts = await accountRepository.GetAllAcounts(cancellationToken);
                Guard.ThrowInvalidOperationIf(!accounts.Any() || accounts is null, Message.Error.ACCOUNTS_EMPTY);

                var accountsRoles = await accountRepository.GetAllAcountRoles(cancellationToken);
                Guard.ThrowInvalidOperationIf(!accountsRoles.Any() || accountsRoles is null, Message.Error.ACCOUNTSROLES_EMPTY);
                
                var roles = await accountRepository.GetAllRoles(cancellationToken);
                Guard.ThrowInvalidOperationIf(roles == null || !roles.Any(), Message.Error.ACCOUNT_NO_ROLES);

                var sessionId = Guid.NewGuid();
                long index = 0;

                var groupedRoles = accountsRoles
                    .Join(
                        roles,
                        ar => ar.RoleId,
                        rl => rl.Id,
                        (ar, rl) => new
                        {
                            Role = rl,
                            AccountId = ar.UserId
                        });
                var list = groupedRoles
                    .Join(
                        accounts,
                        grp => grp.AccountId,
                        acc => acc.Id,
                        (grp, acc) => AccountHelper.ToListItemAccount(index++, acc, grp.Role, securityService, sessionId))
                    .ToList();

                var result = new ListAccountDto()
                {
                    Accounts = list,
                    Count = index
                };

                return ResponseDto<ListAccountDto>.Ok(Message.Success.ALL_ACCOUNT_FETCHED, result);
            }
            catch (Exception ex)
            {
                return ResponseDto<ListAccountDto>.Bad(ex.Message);
            }
        }

        public async Task<ResponseDto<SearchedAccountDto>> FindByIdAsync(string id, CancellationToken cancellationToken)
        {
            try
            {
                var actualId = securityService.DecodeString(id, "ACC");
                if (string.IsNullOrEmpty(actualId))
                    return ResponseDto<SearchedAccountDto>.Bad(Message.Error.INVALID_ACCOUNT_ID);

                var account = await accountRepository.FindById(actualId, cancellationToken);
                Guard.AgainstNull(account, Message.Error.ACCOUNT_NOT_FOUND);

                var roles = await userManager.GetRolesAsync(account);
                Guard.ThrowInvalidOperationIf(roles == null || !roles.Any(), Message.Error.ACCOUNT_NO_ROLES);
                var role = await roleManager.FindByNameAsync(roles.First());
                Guard.AgainstNull(role, Message.Error.ROLE_NOT_FOUND);

                var result = AccountHelper.ToSearchedAccount(account, role, securityService);
                return ResponseDto<SearchedAccountDto>.Ok(Message.Success.ACCOUNT_FOUND, result);
            }
            catch (Exception ex)
            {
                return ResponseDto<SearchedAccountDto>.Bad(ex.Message);
            }
        }

        public async Task<ResponseDto<TaskResult>> SignInAsync(RequestDto<SignInDto> request, CancellationToken cancellationToken)
        {
            try
            {
                await accountRepository.SignInAsync(
                    request.Data.Username,
                    request.Data.Password,
                    request.SecurityDeviceDetails,
                    cancellationToken);
                await masterRepository.SaveAsync(CancellationToken.None);

                var result = TaskResult.Success(Message.Success.ACCOUNT_SIGNEDIN);
                return ResponseDto<TaskResult>.Ok(result.Message, result);
            }
            catch (Exception ex)
            {
                return ResponseDto<TaskResult>.Bad(ex.Message);
            }
        }

        public async Task<ResponseDto<TaskResult>> UnsecureUpdateAccountPasswordByEmailAsync(UnsecureUpdateAccountPasswordDto data, CancellationToken cancellationToken)
        {
            try
            {
                var email = Utils.NormalizeString(data.Email);
                var account = await userManager.FindByEmailAsync(email);
                Guard.AgainstNull(account, Message.Error.ACCOUNT_NOT_FOUND);

                await unsecureAccountRepository.UpdatePasswordAsync(account, data.NewPassword, cancellationToken);
                await masterRepository.SaveAsync(cancellationToken);

                var result = TaskResult.Success(Message.Success.ACCOUNT_PASSWORD_UPDATED_UNSECURE);
                return ResponseDto<TaskResult>.Ok(result.Message, result);
            }
            catch (Exception ex)
            {
                return ResponseDto<TaskResult>.Bad(ex.Message);
            }
        }

        public async Task<ResponseDto<TaskResult>> UpdateAccountPasswordByEmailAsync(UpdateAccountPasswordDto data, CancellationToken cancellationToken)
        {
            try
            {
                var email = Utils.NormalizeString(data.Email);
                var account = await userManager.FindByEmailAsync(email);
                Guard.AgainstNull(account, Message.Error.ACCOUNT_NOT_FOUND);

                var changePassResult = await userManager.ChangePasswordAsync(account, data.OldPassword, data.NewPassword);
                Guard.ThrowInvalidOperationIf(!changePassResult.Succeeded, changePassResult.Errors.Select(e => e.Description).FirstOrDefault() ?? "Failed to change password");


                var result = TaskResult.Success(Message.Success.ACCOUNT_PASSWORD_UPDATED);
                return ResponseDto<TaskResult>.Ok(result.Message, result);
            }
            catch (Exception ex)
            {
                return ResponseDto<TaskResult>.Bad(ex.Message);
            }
        }
    }
}
