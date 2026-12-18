using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TodoListApp.Application.Common.Interfaces.Repositories;
using TodoListApp.Application.Common.Interfaces;
using TodoListApp.Infrastructure.Persistence;
using TodoListApp.Infrastructure.Repositories;
using TodoListApp.Infrastructure.Services;
using TodoListApp.Application.Common.Interfaces.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TodoListApp.Infrastructure.Security;
using TodoListApp.Domain.Services.Implementations;
using TodoListApp.Domain.Services.Interfaces;

namespace TodoListApp.Infrastructure.DI
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
        {
            var cs = config.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string'DefaultConnection' not found.");

            services.AddDbContextPool<ApplicationDbContext>(opt =>
            {
                opt.UseSqlServer(cs, sql =>
                {
                    sql.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);
                });

            #if DEBUG
                opt.EnableSensitiveDataLogging();
       #endif
            });


            // UoW
            services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());

            // Repositories
            services.AddScoped<ITodoRepository, TodoRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IUserRepository, UserRepository>();

            // Services
            services.AddScoped<IPasswordHasher, PasswordHasher>();

            // Domain Services 
            services.AddScoped<IUserDomainService, UserDomainService>();
            services.AddScoped<ITodoDomainService, TodoDomainService>();
            services.AddScoped<ICategoryDomainService, CategoryDomainService>();
            // HealthChecks (استفاده در API)
            services.AddHealthChecks().AddSqlServer(cs, name: "DefaultConnection");

            return services;

        }
    }
}
