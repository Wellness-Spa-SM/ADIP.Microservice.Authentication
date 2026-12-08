using Authentication.Application.Helpers;
using Authentication.Application.Models.Dtos;
using Authentication.Application.Services.Interfaces;
using Authentication.Common;
using Authentication.Common.Constants;
using Authentication.Domain.Interfaces.Repositories;
using Authentication.Domain.Models.Entities;
using Microsoft.AspNetCore.Identity;
using TM.Common.EntityFrameworkCore.Models.Complex;
using TM.Common.Utils;

namespace Authentication.Application.Services.Implementations
{
    public class AccountService(
        IAccountRepository accountRepository,
        IUnsecureAccountRepository unsecureAccountRepository,
        IMasterRepository masterRepository,
        UserManager<Account> userManager) : 
        IAccountService
    {
        public async Task<TaskResult> CreateAccount(RequestDto<CreateAccountDto> request, CancellationToken cancellationToken)
        {
            try
            {
                var account = AccountHelper.ToAccount(request.Data);
                await accountRepository.CreateAsync(
                    account, 
                    request.Data.Password, 
                    request.SecurityDeviceDetails, 
                    cancellationToken);
                return TaskResult.Success(Message.Success.ACCOUNT_CREATED);
            }
            catch (Exception ex)
            {
                return TaskResult.Fail(ex.Message);
            }
        }

        public async Task<TaskResult> SignInAsync(RequestDto<SignInDto> request, CancellationToken cancellationToken)
        {
            try
            {
                await accountRepository.SignInAsync(
                    request.Data.Username,
                    request.Data.Password,
                    request.SecurityDeviceDetails,
                    cancellationToken);
                await masterRepository.SaveAsync(CancellationToken.None);

                return TaskResult.Success(Message.Success.ACCOUNT_CREATED);
            }
            catch (Exception ex)
            {
                return TaskResult.Fail(ex.Message);
            }
        }

        public async Task<TaskResult> UnsecureUpdateAccountPasswordByEmailAsync(UnsecureUpdateAccountPasswordDto data, CancellationToken cancellationToken)
        {
            try
            {
                var email = Utils.NormalizeString(data.Email);
                var account = await userManager.FindByEmailAsync(email);
                Guard.AgainstNull(account, Message.Error.ACCOUNT_NOT_FOUND);

                await unsecureAccountRepository.UpdatePasswordAsync(account, data.NewPassword, cancellationToken);
                await masterRepository.SaveAsync(cancellationToken);

                return TaskResult.Success(Message.Success.ACCOUNT_PASSWORD_UPDATED_UNSECURE);
            }
            catch (Exception ex)
            {
                return TaskResult.Fail(ex.Message);
            }
        }

        public async Task<TaskResult> UpdateAccountPasswordByEmailAsync(UpdateAccountPasswordDto data, CancellationToken cancellationToken)
        {
            try
            {
                var email = Utils.NormalizeString(data.Email);
                var account = await userManager.FindByEmailAsync(email);
                Guard.AgainstNull(account, Message.Error.ACCOUNT_NOT_FOUND);

                var result = await userManager.ChangePasswordAsync(account, data.OldPassword, data.NewPassword);
                Guard.ThrowInvalidOperationIf(!result.Succeeded, result.Errors.Select(e => e.Description).FirstOrDefault() ?? "Failed to change password");

                return TaskResult.Success(Message.Success.ACCOUNT_PASSWORD_UPDATED);
            }
            catch (Exception ex)
            {
                return TaskResult.Fail(ex.Message);
            }
        }
    }
}
