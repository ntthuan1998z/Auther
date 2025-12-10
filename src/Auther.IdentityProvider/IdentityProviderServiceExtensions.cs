using Auther.Domain.Entities;
using Auther.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;

namespace Auther.IdentityProvider
{
    public static class IdentityProviderServiceExtensions
    {
        public static IServiceCollection AddIdentityProviderServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddControllers();

            // Register the Identity services.
            services.AddIdentity<User, IdentityRole>()
                .AddEntityFrameworkStores<AutherDbContext>()
                .AddDefaultTokenProviders();

            services.AddOpenIddict()
                .AddServer(options =>
                {
                    // Enable the token endpoint.
                    options.SetTokenEndpointUris("connect/token");

                    // Enable the client credentials flow.
                    options.AllowClientCredentialsFlow();

                    // Register the signing and encryption credentials.
                    options.AddDevelopmentEncryptionCertificate()
                           .AddDevelopmentSigningCertificate();

                    // Register the ASP.NET Core host and configure the ASP.NET Core options.
                    options.UseAspNetCore()
                           .EnableTokenEndpointPassthrough();
                });

            services.AddAuthentication();
            services.AddAuthorization();

            // Register the worker responsible for creating and seeding the SQL database.
            // Note: in a real world application, this step should be part of a setup script.
            services.AddHostedService<SeedWorker>();

            return services;
        }
    }
}
