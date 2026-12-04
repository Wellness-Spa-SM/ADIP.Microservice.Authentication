using Authentication.Domain.Interfaces;
using Authentication.Domain.Interfaces.Repositories;
using Authentication.Infrastructure.Contexts;
using Authentication.Infrastructure.Handlers;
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
            services.AddScoped<ISeeder, AuditActionSeederRepository>();
            services.AddScoped<ISeeder, RoleSeederRepository>();
            services.AddScoped<ISeeder, AccountSeederRepository>();
            #endregion

            #region REPOSITORIES
            services.AddScoped<IAuditEventRepository, AuditEventRepository>();
            services.AddScoped<IAuditActionRepository, AuditActionRepository>();
            services.AddScoped<ISecurityDeviceRepository, SecurityDeviceRepository>();
            services.AddScoped<IAccountRepository, AccountRepository>();
            services.AddScoped<IUnsecureAccountRepository, UnsecureAccountRepository>();
            services.AddScoped<IMasterRepository, MasterRepository>();
            #endregion

            services.AddScoped<IAuditManager, AuditManager>();
            services.AddScoped<IServerManager, ServerManager>();

            return services;
        }
    }
}
