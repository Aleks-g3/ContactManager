using ContactManager.Server.Contexts;
using ContactManager.Server.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace ContactManager.Server.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationContext context;
        private readonly string? adminEmail;

        public UserRepository(ApplicationContext context, IConfiguration configuration)
        {
            this.context = context;
            this.adminEmail = configuration["Admin:Email"];
        }

        public Task<Contact[]> GetAllUser()
        {
            if (string.IsNullOrEmpty(adminEmail))
            {
                return context.Users.ToArrayAsync();
            }

            return context.Users.Where(u => u.Email != adminEmail).ToArrayAsync();
        }

        public Task<Contact?> GetUserById(string id)
        {
            return context.Users.FirstOrDefaultAsync(u => u.Id == id);
        }
    }
}
