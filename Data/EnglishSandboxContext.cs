using EnglishSandbox.Models;
using Microsoft.EntityFrameworkCore;

namespace EnglishSandbox.Data
{
    public class EnglishSandboxContext(DbContextOptions<EnglishSandboxContext> options)
    : DbContext(options)
    {
        public DbSet<Competency> Competencies { get; set; } = default!;
        public DbSet<Exercise> Exercises { get; set; } = default!;
        public DbSet<User> Users { get; set; } = default!;
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var exercise = modelBuilder.Entity<Exercise>();

            exercise.Property(item => item.MatchingPairsJson).IsRequired();
            exercise.Property(item => item.ScenarioOptionsJson).IsRequired();
            exercise.Property(item => item.CorrectScenarioOptionId);

            exercise.HasOne<Competency>()
                .WithMany()
                .HasForeignKey(item => item.CompetencyId);
            modelBuilder.Entity<User>()
                .HasIndex(user => user.Login)
                .IsUnique();
            exercise.HasOne<User>()
    .WithMany()
    .HasForeignKey(item => item.AuthorId);

        }
    }
}
