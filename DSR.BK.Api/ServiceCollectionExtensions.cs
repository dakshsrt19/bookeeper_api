using DSR.BK.App.Interfaces;
using DSR.BK.App.Services;
using DSR.BK.Infra.Repos;

namespace DSR.BK.Api
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection RegisterServices(this IServiceCollection services)
        {
            // Register Repositories
            services.AddScoped<IUserRepository, UserRepository>();



            // Register Services
            services.AddScoped<IUserService, UserService>();



            return services;
        }
    }
}
