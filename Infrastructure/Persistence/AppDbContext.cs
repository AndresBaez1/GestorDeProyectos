using Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public DbSet<ApprovalRule> ApprovalRules { get; set; }
    public DbSet<ApprovalStatus> ApprovalStatuses { get; set; }
    public DbSet<ProjectApprovalStep> ProjectApprovalSteps { get; set; }
    public DbSet<ApproverRole> ApproverRoles { get; set; }
    public DbSet<Area> Areas { get; set; }
    public DbSet<ProjectProposal> ProjectProposals { get; set; }
    public DbSet<ProjectType> ProjectTypes { get; set; }
    public DbSet<User> Users { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);             
    }
}
