using Authentication.Application.Models.Dtos;
using System;
using System.Collections.Generic;
using System.Text;
using TM.Common.EntityFrameworkCore.Models.Complex;

namespace Authentication.Application.Services.Interfaces
{
    public interface IAccountService
    {
        Task<TaskResult> CreateAccount(RequestDto<CreateAccountDto> request, CancellationToken cancellationToken);
        Task<TaskResult> UpdateAccountPasswordByEmailAsync(UpdateAccountPasswordDto request, CancellationToken cancellationToken);
        Task<TaskResult> UnsecureUpdateAccountPasswordByEmailAsync(UnsecureUpdateAccountPasswordDto request, CancellationToken cancellationToken);
        Task<TaskResult> SignInAsync(RequestDto<SignInDto> request, CancellationToken cancellationToken);
    }
}
