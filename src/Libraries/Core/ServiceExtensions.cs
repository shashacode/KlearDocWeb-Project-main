using Core.Interfaces;
using Core.Services;
using Data.Contexts;
using Data.Repos;
using Data.UnitOfWork;
using GoogleGemini;
using Identity.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using Models.Settings;
using Services.Concrete;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

namespace Core
{
    public static class ServiceExtensions
    {
        public static void AddSharedServices(this IServiceCollection services, IConfiguration config)
        {
            #region Configure
            services.Configure<MailSettings>(config.GetSection("MailSettings"));
            #endregion

            #region Services
            services.AddTransient<IEmailService, EmailService>();
            #endregion
        }
        public static void AddApplicationSqlServer(this IServiceCollection services, IConfiguration config)
        {
            var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING") ?? config.GetConnectionString("DefaultConnection");

            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(connectionString,
                    b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName));
            });
            services.AddTransient<IDbContext, ApplicationDbContext>();

            // Ensure the database is created.
            using var context = services.BuildServiceProvider().GetService<ApplicationDbContext>();
            context.Database.EnsureCreated();
            services.AddIdentity<ApplicationUser, ApplicationRole>().AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders()
               .AddTokenProvider("MyApp", typeof(DataProtectorTokenProvider<ApplicationUser>));

        }
        public static void AddRepoServices(this IServiceCollection services, IConfiguration config)
        {
            services.AddTransient(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            services.AddScoped<IUnitOfWork, UnitOfWork>();
        }
        public static void AddAppServices(this IServiceCollection services, IConfiguration config)
        {
            services.AddTransient<INoteService, NoteService>();

            services.AddTransient<ILoginLogService, LoginLogService>();
        }
        public static void AddAppGeminiServices(this IServiceCollection services, IConfiguration config)
        {
            services.AddGeminiServices(config);
        }

        public static void AddAppAgentsServices(this IServiceCollection services, IConfiguration config)
        {
            services.AddAgentServices(config);
        }
        public static void AddAppVisionServices(this IServiceCollection services, IConfiguration config)
        {
            services.AddVisionServices(config);
        }
        public static void AddAppCors(this IServiceCollection services)
        {
            services.ConfigureApplicationCookie(options =>
            {
                options.Cookie.SameSite = SameSiteMode.None;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            });
            services.AddCors(options =>
            {
                options.AddPolicy("AllFrontEnd", builder =>
                {
                    builder
                        .WithOrigins("http://localhost:3001", "http://localhost:3000", "https://kleardoc.onrender.com") // Replace with your Flutter web app's URL
                        .AllowAnyMethod()
                        .AllowAnyHeader()
                        .AllowCredentials();
                });
            });
        }
    }
}
