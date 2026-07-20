using Login.Domain.ApiClients;
using Login.Domain.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Login.Domain
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDomainServices(this IServiceCollection services)
        {
            services.AddScoped<IAesEncryptionService, AesEncryptionService>();
            return services;
        }

        public static IServiceCollection AddDomainApiClient(this IServiceCollection services)
        {
            services.AddHttpClient<IAuthApiClient, AuthApiClient>();
            return services;
        }

        // Login.Api only — requires AppDbContext already registered
        public static IServiceCollection AddApiDomainServices(this IServiceCollection services)
        {
            services.AddScoped<IEncryptionKeyResolver, EncryptionKeyResolver>();
            services.AddScoped<IJwtService, JwtService>();
            services.AddScoped<IAuthService, AuthService>();
            return services;
        }
    }
}