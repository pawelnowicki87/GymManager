using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;


namespace GymManager.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddMediatR(Assembly.GetExecutingAssembly());

            // dodajemy różne service z apliakcji i wywołamy je w program.cs
            return services;
        }
    }
}
