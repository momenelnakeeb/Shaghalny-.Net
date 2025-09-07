// Data/ApplicationDbContext.cs
namespace ShaghalnyAPI.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Company> Companies { get; set; }
    public DbSet<Job> Jobs { get; set; }
    public DbSet<Application> Applications { get; set; }
    public DbSet<CandidateProfile> CandidateProfiles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User Configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Email).IsRequired().HasMaxLength(256);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.PasswordHash).IsRequired();

            // Configure enum as string
            entity.Property(e => e.Role).HasConversion<string>();

            // Soft delete filter
            entity.HasQueryFilter(e => !e.IsDeleted);

            // Relationships
            entity.HasOne(e => e.Company)
                  .WithMany(c => c.Users)
                  .HasForeignKey(e => e.CompanyId)
                  .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.CandidateProfile)
                  .WithOne(cp => cp.User)
                  .HasForeignKey<CandidateProfile>(cp => cp.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Company Configuration
        modelBuilder.Entity<Company>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Name).IsUnique();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).IsRequired().HasMaxLength(2000);
            entity.Property(e => e.Industry).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Website).HasMaxLength(500);
            entity.Property(e => e.Address).IsRequired().HasMaxLength(500);
            entity.Property(e => e.LogoUrl).HasMaxLength(500);

            entity.Property(e => e.Status).HasConversion<string>();
            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // Job Configuration
        modelBuilder.Entity<Job>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).IsRequired().HasMaxLength(5000);
            entity.Property(e => e.Requirements).IsRequired().HasMaxLength(3000);
            entity.Property(e => e.Location).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Skills).HasColumnType("nvarchar(max)");

            entity.Property(e => e.Type).HasConversion<string>();
            entity.Property(e => e.ExperienceLevel).HasConversion<string>();
            entity.Property(e => e.Status).HasConversion<string>();

            entity.Property(e => e.MinSalary).HasColumnType("decimal(18,2)");
            entity.Property(e => e.MaxSalary).HasColumnType("decimal(18,2)");

            entity.HasQueryFilter(e => !e.IsDeleted);

            // Relationships
            entity.HasOne(e => e.Company)
                  .WithMany(c => c.Jobs)
                  .HasForeignKey(e => e.CompanyId)
                  .OnDelete(DeleteBehavior.Cascade);

            // Indexes for better performance
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.Type);
            entity.HasIndex(e => e.ExperienceLevel);
            entity.HasIndex(e => e.Location);
            entity.HasIndex(e => e.PublishedAt);
        });

        // Application Configuration
        modelBuilder.Entity<Application>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CoverLetter).HasMaxLength(2000);
            entity.Property(e => e.ReviewNotes).HasMaxLength(1000);
            entity.Property(e => e.ReviewedBy).HasMaxLength(256);

            entity.Property(e => e.Status).HasConversion<string>();
            entity.HasQueryFilter(e => !e.IsDeleted);

            // Relationships
            entity.HasOne(e => e.Candidate)
                  .WithMany(u => u.Applications)
                  .HasForeignKey(e => e.CandidateId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Job)
                  .WithMany(j => j.Applications)
                  .HasForeignKey(e => e.JobId)
                  .OnDelete(DeleteBehavior.Cascade);

            // Unique constraint to prevent duplicate applications
            entity.HasIndex(e => new { e.CandidateId, e.JobId }).IsUnique();

            // Performance indexes
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.CreatedAt);
        });

        // CandidateProfile Configuration
        modelBuilder.Entity<CandidateProfile>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Summary).HasMaxLength(2000);
            entity.Property(e => e.Skills).HasColumnType("nvarchar(max)");
            entity.Property(e => e.Education).HasColumnType("nvarchar(max)");
            entity.Property(e => e.WorkExperience).HasColumnType("nvarchar(max)");
            entity.Property(e => e.CertificationsAndAchievements).HasColumnType("nvarchar(max)");
            entity.Property(e => e.ResumeUrl).HasMaxLength(500);
            entity.Property(e => e.LinkedInProfile).HasMaxLength(500);
            entity.Property(e => e.GitHubProfile).HasMaxLength(500);
            entity.Property(e => e.PortfolioUrl).HasMaxLength(500);
            entity.Property(e => e.ExpectedSalary).HasColumnType("decimal(18,2)");

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // Seed Data
        SeedData(modelBuilder);
    }

    public override int SaveChanges()
    {
        UpdateTimestamps();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateTimestamps();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void UpdateTimestamps()
    {
        var entries = ChangeTracker.Entries()
            .Where(e => e.Entity is BaseEntity && (
                e.State == EntityState.Added || e.State == EntityState.Modified));

        foreach (var entityEntry in entries)
        {
            var entity = (BaseEntity)entityEntry.Entity;

            if (entityEntry.State == EntityState.Added)
            {
                entity.CreatedAt = DateTime.UtcNow;
            }

            entity.UpdatedAt = DateTime.UtcNow;
        }
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        // Seed Developer User
        var developerId = Guid.NewGuid();
        modelBuilder.Entity<User>().HasData(new User
        {
            Id = developerId,
            Email = "developer@shaghalny.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Developer@123"),
            FirstName = "System",
            LastName = "Developer",
            Role = UserRole.Developer,
            EmailConfirmed = true,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });

        // Seed Sample Company
        var companyId = Guid.NewGuid();
        modelBuilder.Entity<Company>().HasData(new Company
        {
            Id = companyId,
            Name = "Tech Solutions Inc.",
            Description = "Leading technology solutions provider",
            Industry = "Information Technology",
            Website = "https://techsolutions.com",
            Address = "123 Tech Street, Cairo, Egypt",
            Status = CompanyStatus.Approved,
            JobPostingLimit = 10,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
    }
}