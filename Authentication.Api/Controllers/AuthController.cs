using Authentication.Application.Models.Dtos;
using Authentication.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using TM.Common.EntityFrameworkCore.Models.Complex;
using TM.Common.EntityFrameworkCore.Models.Dtos;

namespace Authentication.Api.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController(IAccountService accountService) : ControllerBase
    {

        [HttpPost("sign-in")]
        public async Task<ResponseDto<TaskResult>> SignIn([FromBody] RequestDto<SignInDto> data, CancellationToken cancellationToken)
        {
            return await accountService.SignInAsync(data, cancellationToken);
        }

    }
}
