using Microsoft.AspNetCore.Mvc;
using TM.Common.Utils;
using Authentication.Application.Services.Interfaces;
using Authentication.Application.Models.Dtos;
using Microsoft.AspNetCore.Identity;
using Authentication.Domain.Models.Entities;
using TM.Common.EntityFrameworkCore.Models.Complex;
using TM.Common.Utils.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Authentication.Api.Constants.StaticDetails;
using Sqids;
using TM.Common.EntityFrameworkCore.Models.Dtos;

namespace Authentication.Api.Controllers
{
    [Route("api/security/hidden")]
    [ApiController]
    //[Host("*:5050")]
    //[Authorize(Policy = Policies.Permisions.SECURITY)]
    public class SecurityController(
        ISeederManager seederManager,
        IAccountService accountService,
        IPasswordHasher<Account> passwordHasher,
        ISecurityService securityService) : ControllerBase
    {
        [HttpPost("hash/{prefix}/{idIteration:int}/{count:int}/{isExtended:bool}")]
        public IList<string> GetHash(string prefix = "", int idIteration = 1, int count = 1, bool isExtended = false)
        {
            var list = new List<string>();
            for (int x = 0; x<count; x++)
                list.Add(isExtended? Security.GenerateExtendedGuid(prefix, idIteration) : Guid.NewGuid().ToString());

            return list;
        }


        [HttpGet("hash/seqid/enc/{value}/{prefix}")]
        public string GetSequentialId(string value, string prefix = "ACC")
        {
            return securityService.EncodeString(value, prefix);
        }

        [HttpGet("hash/seqid/dec/{value}/{prefix}")]
        public string GetActualId(string value, string prefix = "ACC")
        {
            return securityService.DecodeString(value, prefix);
        }

        [HttpPost("hash/password")]
        public string GetPasswordHash([FromBody] string plainTextPassword)
        {
            return passwordHasher.HashPassword(null, plainTextPassword);
        }

        [HttpPatch("account/password")]
        public async Task<ResponseDto<TaskResult>> UpdatePasswordHash([FromBody] UnsecureUpdateAccountPasswordDto data, CancellationToken cancellationToken)
        {
            return await accountService.UnsecureUpdateAccountPasswordByEmailAsync(data, cancellationToken);
        }

        [HttpPost("seed/async")]
        public async Task<string> SeedAsync(CancellationToken cancellationToken)
        {
            await seederManager.RunAsync(cancellationToken);
            return "Success";
        }

        [HttpPost("seed")]
        public string Seed(CancellationToken cancellationToken)
        {
            seederManager.Run(cancellationToken);
            return "Success";
        }
    }
}
