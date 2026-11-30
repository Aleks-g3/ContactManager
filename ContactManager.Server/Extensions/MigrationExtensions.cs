using ContactManager.Server.Contexts;
using ContactManager.Server.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ContactManager.Server.Extensions
{
    public static class MigrationExtensions
    {
        public static async Task ApplyMigrationsAsync(this IApplicationBuilder app)
        {
            using IServiceScope scope = app.ApplicationServices.CreateScope();
            using ApplicationContext contactContext = scope.ServiceProvider.GetRequiredService<ApplicationContext>();

            await contactContext.Database.MigrateAsync();

            if (!await contactContext.Users.AnyAsync())
            {
                await AddAdminUserAsync(scope);
            }
        }

        private static async Task AddAdminUserAsync(IServiceScope scope)
        {
            var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
            var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(MigrationExtensions));

            var email = configuration["Admin:Email"];
            var password = configuration["Admin:Password"];

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                logger.LogWarning(
                    "Admin seeding skipped. Set 'Admin:Email' and 'Admin:Password' with 'dotnet user-secrets' or environment variables.");
                return;
            }

            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Contact>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            var user = new Contact
            {
                Name = "technican",
                Surname = "technican",
                PhoneNumber = "1234567891",
                Category = Category.Private,
                BirthDate = DateTime.Now,
                Email = email,
            };

            var userStore = scope.ServiceProvider.GetRequiredService<IUserStore<Contact>>();
            var emailStore = (IUserEmailStore<Contact>)userStore;

            await userStore.SetUserNameAsync(user, email, CancellationToken.None);
            await emailStore.SetEmailAsync(user, email, CancellationToken.None);

            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                logger.LogError("Admin seeding failed: {Errors}", string.Join(", ", result.Errors.Select(error => error.Description)));
                return;
            }

            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            await userManager.AddToRoleAsync(user, "Admin");
        }
    }
}
