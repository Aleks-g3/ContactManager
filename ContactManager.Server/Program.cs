
using ContactManager.Server.Contexts;
using ContactManager.Server.Entities;
using ContactManager.Server.Exceptions;
using ContactManager.Server.Extensions;
using ContactManager.Server.Repositories;
using ContactManager.Server.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ContactManager.Server
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddProblemDetails();
            builder.Services.AddExceptionHandler<NotFoundExceptionHandler>();

            // Add services to the container.
            builder.Services.AddAuthorization();
            builder.Services.AddAuthentication(opt =>
            {
                opt.DefaultChallengeScheme = IdentityConstants.BearerScheme;
                opt.DefaultAuthenticateScheme = IdentityConstants.BearerScheme;
            }).AddCookie(IdentityConstants.ApplicationScheme)
                .AddBearerToken(IdentityConstants.BearerScheme);

            builder.Services.AddIdentityCore<Contact>(opt => opt.User.RequireUniqueEmail = true)
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<ApplicationContext>()
                .AddApiEndpoints();

            builder.Services.AddDbContext<ApplicationContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IUserService, UserService>();

            var app = builder.Build();

            app.UseExceptionHandler();

            app.UseDefaultFiles();
            app.UseStaticFiles();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();

                await app.ApplyMigrationsAsync();
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapCustomIdentityApi<Contact>();

            app.MapFallbackToFile("/index.html");

            app.Run();
        }
    }
}
