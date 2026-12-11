using Authentication.Application.Services.Implementations;
using Sqids;

namespace Authentication.Api.Extensions.Program
{
    public static class EndpointConfigExtension
    {
        public static void AddEndpointConfigs(this WebApplicationBuilder builder)
        {

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();
            builder.Services.AddSingleton(SecurityService.GetSqidEncoderConfigLong());
            builder.Services.AddSingleton(SecurityService.GetSqidEncoderConfigULong());
        }
    }
}
