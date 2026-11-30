using Authentication.Domain.Interfaces.Repositories;
using Authentication.Infrastructure.Contexts;
using Authentication.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;
using TM.Common.Utils.Interfaces;

namespace Authentication.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            #region SEEDERS
            services.AddScoped<ISeeder, AccountStatusSeederRepository>();
            services.AddScoped<ISeeder, RoleSeederRepository>();
            services.AddScoped<ISeeder, AccountSeederRepository>();
            #endregion

            #region REPOSITORIES
            services.AddScoped(typeof(IBaseRepository<,>), typeof(BaseEntityRepository<,>));
            services.AddScoped<IAuditEventRepository, AuditEventRepository>();
            services.AddScoped<IAuditActionRepository, AuditActionRepository>();
            services.AddScoped<ISecurityDeviceRepository, DeviceRepository>();
            services.AddScoped<IAccountRepository, AccountRepository>();
            services.AddScoped<IUnsecureAccountRepository, UnsecureAccountRepository>();
            services.AddScoped<IMasterRepository, MasterRepository>();
            #endregion

            return services;
        }
    }
}
