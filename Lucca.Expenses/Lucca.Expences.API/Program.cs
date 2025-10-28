using FluentValidation;
using Lucca.Expences.API.Configurations;
using Lucca.Expences.Application.Dtos;
using Lucca.Expences.Application.Interfaces;
using Lucca.Expences.Application.Mappers;
using Lucca.Expences.Application.Services;
using Lucca.Expences.Application.Validators;
using Lucca.Expences.Domain.Interfaces;
using Lucca.Expences.Infrastructure.EF;
using Lucca.Expences.Infrastructure.EF.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Serilog;
using Serilog.Core;
using Serilog.Events;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Lucca.Expences.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
            IHostEnvironment env = builder.Environment;
            builder.Configuration
                .AddJsonFile("appsettings.json", optional: false)
                .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true);

            var levelSwitch = new LoggingLevelSwitch(LogEventLevel.Information);
            builder.Host.UseSerilog((hostingContext, service, loggerConfig) =>
            {
                loggerConfig
                .MinimumLevel.ControlledBy(levelSwitch)
                .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                .Enrich.FromLogContext();
                //Si on est en env de dev on utilise un fichier local
                if (hostingContext.HostingEnvironment.IsDevelopment())
                {
                    loggerConfig.WriteTo.File
                    (
                        path: @"C:\TEMP\Lucca.Expences\log.txt",
                        rollingInterval: RollingInterval.Day,
                        retainedFileCountLimit: 7,
                        shared: true);
                }
            });

            builder.Services.AddSingleton(levelSwitch);
            Configure(builder.Services, builder.Configuration, env);
            WebApplication app = builder.Build();
            Configure(app);
            app.Run();
        }

        private static void Configure(IServiceCollection services, IConfiguration configuration, IHostEnvironment env)
        {
            //Entity framwork
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("SqlServerConnection"));
            });

            //Mappers
            //services.AddAutoMapper(options =>  AppDomain.CurrentDomain.GetAssemblies());
            services.AddAutoMapper(config =>
            {
                config.AddProfile<ExpenseProfil>();
                config.AddProfile<UserProfil>();
            });

            //Validators
            services.AddTransient<IValidator<CreateExpenseDto>, CreateExpenseValidator>();

            //Services
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IExpenseService, ExpenseService>();

            //Repositories
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IExpenseRepository, ExpenseRepository>();
            services.AddScoped<ICurrencyCodeRepository, CurrencyCodeRepository>();




            //http context
            services.AddHttpContextAccessor();
            services.AddTransient<IConfigureOptions<SwaggerGenOptions>, ConfigureSwaggerOptions>()
                .AddSwaggerGen();

            services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                    options.JsonSerializerOptions.NumberHandling = JsonNumberHandling.Strict;
                    options.JsonSerializerOptions.WriteIndented = true;
                    options.JsonSerializerOptions.AllowTrailingCommas = false;
                    options.JsonSerializerOptions.Converters.Clear();
                });

            services.AddEndpointsApiExplorer();
        }

        private static void Configure(WebApplication app)
        {
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger(c =>
                {
                    c.OpenApiVersion = Microsoft.OpenApi.OpenApiSpecVersion.OpenApi2_0;
                });
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/swagger/V1/swagger.json", "LUCCA EXPENCES API V1");
                });

                app.UseHttpsRedirection();
                app.UseAuthorization();
                app.MapControllers();
            }
        }
    }
}