using static System.Console;
using Microsoft.EntityFrameworkCore;
using Npgsql.EntityFrameworkCore.PostgreSQL;
using LinguaMateWebApi.Models;

namespace LinguaMateWebApi
{
    public class LinguaMate : DbContext
    {
        public DbSet<User>? Users { get; set; }
        public DbSet<Lesson>? Lessons { get; set; }
        public DbSet<Word>? Words { get; set; }
        public DbSet<UserProgress>? UsersProgresses { get; set; }
        public LinguaMate(DbContextOptions<LinguaMate> options) : base(options)
        {

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=linguamate;Username=postgres;Password=123");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserProgress>().Property(up => up.CorrectAnswers).HasDefaultValue(0.0);
            modelBuilder.Entity<UserProgress>().Property(up => up.IncorrectAnswers).HasDefaultValue(0.0);

            modelBuilder.Entity<UserProgress>()
                .HasOne(up => up.Word)
                .WithMany(w => w.Progress)
                .HasForeignKey(up => up.WordId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserProgress>()
                .HasOne(up => up.User)
                .WithMany(w => w.Progress) 
                .HasForeignKey(up => up.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
