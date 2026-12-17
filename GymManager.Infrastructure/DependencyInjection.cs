using GymManager.Application.Common.Interfaces;
using GymManager.Infrastructure.Persistance;
using GymManager.Infrastructure.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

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

            services.AddSingleton<IAppSettingsService, AppSettingsService>();

            // dodajemy różne service z apliakcji i wywołamy je w program.cs
            return services;


        }

        public static IApplicationBuilder UseInfrastructure(this IApplicationBuilder app, IApplicationDbContext context, IAppSettingsService applicationDbContext)
        {
            applicationDbContext.Update(context).GetAwaiter().GetResult();

            return app;
        }
    }
}
