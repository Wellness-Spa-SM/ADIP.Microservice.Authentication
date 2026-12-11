using Authentication.Application.Models.Dtos;
using Authentication.Application.Models.Dtos.Responses;
using Authentication.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using TM.Common.EntityFrameworkCore.Models.Complex;
using TM.Common.EntityFrameworkCore.Models.Dtos;

namespace Authentication.Api.Controllers
{
    [Route("api/account")]
    [ApiController]
    public class AccountController(
        IAccountService accountService, 
        ISecurityService securityService) : ControllerBase
    {
        [HttpGet]
        public async Task<ResponseDto<ListAccountDto>> GetAccount(CancellationToken cancellationToken)
        {
            return await accountService.FindAllAcounts(cancellationToken);
        }

        [HttpGet("{id}")]
        public async Task<ResponseDto<SearchedAccountDto>> GetAccount(string id, CancellationToken cancellationToken)
        {
            return await accountService.FindByIdAsync(id, cancellationToken);
        }

        [HttpPost]
        public async Task<ResponseDto<TaskResult>> CreateAccount([FromBody] RequestDto<CreateAccountDto> data, CancellationToken cancellationToken)
        {
            return await accountService.CreateAccount(data, cancellationToken);
        }

        [HttpPatch]
        public async Task<ResponseDto<TaskResult>> UpdateAccountPassword([FromBody] UpdateAccountPasswordDto data, CancellationToken cancellationToken)
        {
            return await accountService.UpdateAccountPasswordByEmailAsync(data, cancellationToken);
        }

    }
}
