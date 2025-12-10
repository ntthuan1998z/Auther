using Auther.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Auther.Infrastructure.Persistence
{
    public class AutherDbContext : IdentityDbContext<User>
    {
        public AutherDbContext(DbContextOptions<AutherDbContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }
    }
}
