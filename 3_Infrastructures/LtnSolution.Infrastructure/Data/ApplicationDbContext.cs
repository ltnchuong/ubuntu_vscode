using LtnSolution.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LtnSolution.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<AppUser, AppRole, string>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AppUser>(entity => 
            {
                entity.ToTable("Users"); // Đặt tên bảng cụ thể trong Postgres
            });

            modelBuilder.Entity<AppRole>(entity => 
            {
                entity.ToTable("Roles");
            });
        }

        // Add DbSet<TEntity> properties here
    }
}
