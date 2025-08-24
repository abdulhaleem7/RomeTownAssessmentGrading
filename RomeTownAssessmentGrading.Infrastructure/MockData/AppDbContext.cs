using Microsoft.EntityFrameworkCore;
using RomeTownAssessmentGrading.Domain.Models;
using RomeTownAssessmentGrading.Domain.Enums;
using System.Linq;
using RomeTownAssessmentGrading.Infrastructure.MockData.BasicSeeding;

namespace RomeTownAssessmentGrading.Infrastructure.MockData
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        public DbSet<Question> Questions { get; set; }
        public DbSet<TraitScore> TraitScores { get; set; }
        public DbSet<TraitScoreSummary> TraitScoreSummaries { get; set; }
        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<Response> Responses { get; set; }
        public DbSet<AssessmentSubmission> AssessmentSubmissions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Question>().HasKey(q => q.Id);
            modelBuilder.Entity<Response>().HasKey(r => r.Id);
            modelBuilder.Entity<Candidate>().HasKey(r => r.Id);
            modelBuilder.Entity<AssessmentSubmission>().HasKey(a => a.Id);
            base.OnModelCreating(modelBuilder);
        }
    }
}
