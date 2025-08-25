using Microsoft.Extensions.DependencyInjection;
using Application.Interfaces.Services;
using Application.Services;

namespace Application
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<ITaskItemService, TaskItemService>();
            services.AddScoped<IJwtTokenService, JwtTokenService>(); 

            return services;
        }
    }
}
