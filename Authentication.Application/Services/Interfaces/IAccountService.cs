using Authentication.Application.Models.Dtos;
using Authentication.Application.Models.Dtos.Responses;
using System;
using System.Collections.Generic;
using System.Text;
using TM.Common.EntityFrameworkCore.Models.Complex;
using TM.Common.EntityFrameworkCore.Models.Dtos;

namespace Authentication.Application.Services.Interfaces
{
    public interface IAccountService
    {
        Task<ResponseDto<TaskResult>> CreateAccount(RequestDto<CreateAccountDto> request, CancellationToken cancellationToken);
        Task<ResponseDto<TaskResult>> UpdateAccountPasswordByEmailAsync(UpdateAccountPasswordDto request, CancellationToken cancellationToken);
        Task<ResponseDto<TaskResult>> UnsecureUpdateAccountPasswordByEmailAsync(UnsecureUpdateAccountPasswordDto request, CancellationToken cancellationToken);
        Task<ResponseDto<TaskResult>> SignInAsync(RequestDto<SignInDto> request, CancellationToken cancellationToken);
        Task<ResponseDto<SearchedAccountDto>> FindByIdAsync(string id, CancellationToken cancellationToken);
        Task<ResponseDto<ListAccountDto>> FindAllAcounts(CancellationToken cancellationToken);
    }
}
