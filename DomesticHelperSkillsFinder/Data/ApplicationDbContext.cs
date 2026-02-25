using DomesticHelperSkillsFinder.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace DomesticHelperSkillsFinder.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Table for user skills
        public DbSet<UserSkill> UserSkills { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure UserSkill → ApplicationUser relationship
            builder.Entity<UserSkill>(entity =>
            {
                entity.HasKey(us => us.Id);

                entity.Property(us => us.SkillName)
                      .IsRequired();

                entity.Property(us => us.UserId)
                      .IsRequired();

                entity.HasOne(us => us.User)
                      .WithMany(u => u.Skills)
                      .HasForeignKey(us => us.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}