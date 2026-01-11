using Microsoft.EntityFrameworkCore;
using JobBoardAPI.Models;

namespace JobBoardAPI.Data
{
    public class JobBoardContext : DbContext
    {
        public JobBoardContext(DbContextOptions<JobBoardContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Company> Companies { get; set; } = null!;
        public DbSet<JobPosting> JobPostings { get; set; } = null!;
        public DbSet<CandidateProfile> CandidateProfiles { get; set; } = null!;
        public DbSet<Application> Applications { get; set; } = null!;
        public DbSet<SavedJob> SavedJobs { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ============ USER CONFIGURATION ============
            modelBuilder.Entity<User>()
                .HasKey(u => u.Id);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .Property(u => u.CreatedAt)
                .HasColumnType("datetime")
                .HasDefaultValueSql("NOW()");

            modelBuilder.Entity<User>()
                .Property(u => u.IsActive)
                .HasDefaultValue(true);

            // User to Company (One-to-One)
            modelBuilder.Entity<User>()
                .HasOne(u => u.Company)
                .WithOne(c => c.Employer)
                .HasForeignKey<Company>(c => c.EmployerId)
                .OnDelete(DeleteBehavior.Cascade);

            // User to CandidateProfile (One-to-One)
            modelBuilder.Entity<User>()
                .HasOne(u => u.CandidateProfile)
                .WithOne(cp => cp.User)
                .HasForeignKey<CandidateProfile>(cp => cp.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // User to Application (One-to-Many)
            modelBuilder.Entity<User>()
                .HasMany(u => u.Applications)
                .WithOne(a => a.Candidate)
                .HasForeignKey(a => a.CandidateId)
                .OnDelete(DeleteBehavior.Cascade);

            // ============ COMPANY CONFIGURATION ============
            modelBuilder.Entity<Company>()
                .HasKey(c => c.Id);

            modelBuilder.Entity<Company>()
                .Property(c => c.CreatedAt)
                .HasColumnType("datetime")
                .HasDefaultValueSql("NOW()");

            // Company to JobPosting (One-to-Many)
            modelBuilder.Entity<Company>()
                .HasMany(c => c.JobPostings)
                .WithOne(j => j.Company)
                .HasForeignKey(j => j.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);

            // ============ JOBPOSTING CONFIGURATION ============
            modelBuilder.Entity<JobPosting>()
                .HasKey(j => j.Id);

            modelBuilder.Entity<JobPosting>()
                .Property(j => j.PostedDate)
                .HasColumnType("datetime")
                .HasDefaultValueSql("NOW()");

            modelBuilder.Entity<JobPosting>()
                .Property(j => j.IsActive)
                .HasDefaultValue(true);

            modelBuilder.Entity<JobPosting>()
                .Property(j => j.ViewCount)
                .HasDefaultValue(0);

            // JobPosting to Application (One-to-Many)
            modelBuilder.Entity<JobPosting>()
                .HasMany(j => j.Applications)
                .WithOne(a => a.JobPosting)
                .HasForeignKey(a => a.JobPostingId)
                .OnDelete(DeleteBehavior.Cascade);

            // JobPosting to SavedJob (One-to-Many)
            modelBuilder.Entity<JobPosting>()
                .HasMany(j => j.SavedJobs)
                .WithOne(s => s.JobPosting)
                .HasForeignKey(s => s.JobPostingId)
                .OnDelete(DeleteBehavior.Cascade);

            // ============ CANDIDATEPROFILE CONFIGURATION ============
            modelBuilder.Entity<CandidateProfile>()
                .HasKey(cp => cp.Id);

            modelBuilder.Entity<CandidateProfile>()
                .Property(cp => cp.UpdatedAt)
                .HasColumnType("datetime")
                .HasDefaultValueSql("NOW()");

            // ============ APPLICATION CONFIGURATION ============
            modelBuilder.Entity<Application>()
                .HasKey(a => a.Id);

            modelBuilder.Entity<Application>()
                .Property(a => a.ApplicationDate)
                .HasColumnType("datetime")
                .HasDefaultValueSql("NOW()");

            modelBuilder.Entity<Application>()
                .Property(a => a.Status)
                .HasDefaultValue("Received");

            // Composite unique constraint (prevent duplicate applications)
            modelBuilder.Entity<Application>()
                .HasIndex(a => new { a.CandidateId, a.JobPostingId })
                .IsUnique()
                .HasDatabaseName("IX_Application_Unique_Candidate_Job");

            // ============ SAVEDJOB CONFIGURATION ============
            modelBuilder.Entity<SavedJob>()
                .HasKey(s => s.Id);

            modelBuilder.Entity<SavedJob>()
                .Property(s => s.SavedDate)
                .HasColumnType("datetime")
                .HasDefaultValueSql("NOW()");

            modelBuilder.Entity<SavedJob>()
                .HasOne(s => s.Candidate)
                .WithMany()
                .HasForeignKey(s => s.CandidateId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SavedJob>()
                .HasOne(s => s.JobPosting)
                .WithMany(j => j.SavedJobs)
                .HasForeignKey(s => s.JobPostingId)
                .OnDelete(DeleteBehavior.Cascade);

            // Composite unique constraint (prevent duplicate saves)
            modelBuilder.Entity<SavedJob>()
                .HasIndex(s => new { s.CandidateId, s.JobPostingId })
                .IsUnique()
                .HasDatabaseName("IX_SavedJob_Unique_Candidate_Job");
        }
    }
}