using Microsoft.EntityFrameworkCore;
using QuizMaster.Mvc.Models;

namespace QuizMaster.Mvc.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Quiz> Quizzes => Set<Quiz>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<Answer> Answers => Set<Answer>();
    public DbSet<QuizResult> QuizResults => Set<QuizResult>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Store the Difficulty enum as a string ("Easy", "Medium", "Hard").
        modelBuilder.Entity<Quiz>()
            .Property(q => q.Difficulty)
            .HasConversion<string>();
    }
}
