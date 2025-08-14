using TaskManager.Business.Services.Abstract;
using TaskManager.Business.Services.Concrete;

namespace TaskManager.API.Extensions
{
    public static class ServiceExtensions
    {
        public static void AddServiceExtensions(this IServiceCollection services, IConfiguration configuration) 
        {
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IJwtSettings, JwtService>();
            services.AddScoped(typeof(IGeneric<>), typeof(MongoGenericService<>));
        }
    }
}
