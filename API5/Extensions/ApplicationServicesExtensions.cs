namespace API5.Extensions
using Demo5.Application.Interfaces;
using Demo5.Application.Services;
using Demo5.Infrastructure.Data;
using Demo5.Infrastructure.Services;
using Demo5.Infrastructure.UnitOfWork;
using Microsoft.EntityFrameworkCore;
    public static class ApplicationServicesExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration config)
        {
            services.AddDbContext<DemoContext>(opt =>
            {
                opt.UseInMemoryDatabase("Demo5Db");  // Demo only
            });

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ITokenService, TokenService>();

            services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

            return services;
        }
    }
}
