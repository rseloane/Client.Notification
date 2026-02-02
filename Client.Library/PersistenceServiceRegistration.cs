using Client.Library.Repository;
using Client.Library.Repository.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Client.Library
{
    public static class PersistenceServiceRegistration
    {
        public static IServiceCollection AddPersistenceService(this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<ClientDatabaseContext>(option => {
                option.UseSqlServer(configuration.GetConnectionString("Database"));

                //services.AddScoped(typeof(GenericRepository<>), typeof(IGenericRepository<>));
                //services.AddTransient<IClientRepository, ClientRepository>();
                services.AddScoped<IUnitOfWork, UnitOfWork>();

            });
            return services;
        }
    }
}
