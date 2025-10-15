using System.Data;
using FooBarAirlineCompany.API.AppLogic;
using FooBarAirlineCompany.API.DiExtensions.Options;
using FooBarAirlineCompany.Application.Repositories.Interfaces;
using FooBarAirlineCompany.Application.Services;
using FooBarAirlineCompany.Application.Services.Abstractions;
using FooBarAirlineCompany.DataAccess.Repositories;
using Microsoft.Extensions.Options;
using Npgsql;

namespace FooBarAirlineCompany.API.DiExtensions
{
    public static class DiExtensions
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddProblemDetails();
            services.AddExceptionHandler<GlobalExceptionHandler>();
            
            services.AddScoped<IDocumentsRepository, DocumentsRepositoryPostgresImpl>();
            services.AddScoped<IFlightTicketsRepository, FlightTicketsRepositoryPostgresImpl>();
            services.AddScoped<IPassengersRepository, PassengersRepositoryPostgresImpl>();
            services.AddScoped<IReportsRepository, ReportRepositoryPostgresImpl>();

            services.AddScoped<IReportsService, ReportsService>();
            services.AddScoped<IDocumentsService, DocumentsService>();
            services.AddScoped<IPassengersService, PassengersService>();
            services.AddScoped<IFlightTicketsService, FlightTicketsService>();

            
            return services;
        }
        
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, WebApplicationBuilder builder)
        {
            builder.Services.Configure<ConnectionStringsOptions>(
                builder.Configuration.GetSection("ConnectionStrings"));
            
            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
            
            services.AddScoped<IDbConnection>(sp =>
            {
                var options = sp.GetRequiredService<IOptions<ConnectionStringsOptions>>().Value;
                
                return new NpgsqlConnection(options.DefaultConnection);
            });
            
            return services;
        }
    }
}