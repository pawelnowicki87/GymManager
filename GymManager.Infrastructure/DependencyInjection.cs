using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Gmail.v1;
using Google.Apis.Http;
using Google.Apis.Services;
using GymManager.Application.Common.Interfaces;
using GymManager.Infrastructure.Persistance;
using GymManager.Infrastructure.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GymManager.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IApplicationDbContext, ApplicationDbContext>();

            var connectionString = configuration.GetConnectionString("DefaultConnection");

            services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString)
                .EnableSensitiveDataLogging());

            services.AddSingleton(_ => new GoogleAuthorizationCodeFlow(new GoogleAuthorizationCodeFlow.Initializer
            {
                ClientSecrets = new ClientSecrets
                {
                    ClientId = GetRequiredGmailSetting(configuration, "ClientId"),
                    ClientSecret = GetRequiredGmailSetting(configuration, "ClientSecret")
                },
                Scopes = new[] { GmailService.Scope.GmailSend }
            }));
            services.AddSingleton(provider => new GmailService(new BaseClientService.Initializer
            {
                HttpClientInitializer = new UserCredential(
                    provider.GetRequiredService<GoogleAuthorizationCodeFlow>(),
                    "gymmanager-sender",
                    new TokenResponse { RefreshToken = GetRequiredGmailSetting(configuration, "RefreshToken") }),
                ApplicationName = "GymManager",
                DefaultExponentialBackOffPolicy = ExponentialBackOffPolicy.None
            }));
            services.AddSingleton(provider => new Lazy<GmailService>(() => provider.GetRequiredService<GmailService>()));
            services.AddSingleton<IEmail, Email>();
            services.AddSingleton<IAppSettingsService, AppSettingsService>();

            // dodajemy różne service z apliakcji i wywołamy je w program.cs
            return services;


        }

        private static string GetRequiredGmailSetting(IConfiguration configuration, string name)
        {
            var value = configuration[$"Gmail:{name}"];
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidOperationException($"Brak ustawienia Gmail:{name}. Skonfiguruj autoryzację Gmail API.");

            return value;
        }

        public static IApplicationBuilder UseInfrastructure(this IApplicationBuilder app, 
            IApplicationDbContext context, 
            IAppSettingsService appSettingsService,
            IEmail email)
        {
            appSettingsService.Update(context).GetAwaiter().GetResult();
            email.Update(appSettingsService).GetAwaiter().GetResult();


            return app;
        }
    }
}
