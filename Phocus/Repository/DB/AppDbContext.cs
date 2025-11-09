using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Phocus.Models.Entities;

namespace Phocus.Repository.DB
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<User, IdentityRole<Guid>, Guid>(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.HasDefaultSchema("public");

            modelBuilder.Entity<User>().ToTable("user_t", "auth");
            modelBuilder.Entity<IdentityRole<Guid>>().ToTable("roles", "auth");
            modelBuilder.Entity<IdentityUserClaim<Guid>>().ToTable("user_claims", "auth");
            modelBuilder.Entity<IdentityUserRole<Guid>>().ToTable("user_roles", "auth");
            modelBuilder.Entity<IdentityUserLogin<Guid>>().ToTable("user_logins", "auth");
            modelBuilder.Entity<IdentityUserToken<Guid>>().ToTable("user_tokens", "auth");
            modelBuilder.Entity<IdentityRoleClaim<Guid>>().ToTable("role_claims", "auth");
        }
    }
}
