using Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;


namespace Infrastructure.Persistence.Configurations;

public class ConfigureApprovalStep : IEntityTypeConfiguration<ProjectApprovalStep>
{
    public void Configure(EntityTypeBuilder<ProjectApprovalStep> builder)
    {
        builder.ToTable("ProjectApprovalStep");
        builder.HasKey(s => s.Id);

        // Propiedades
        builder.Property(s => s.Id)
            .HasColumnType("bigint")
            .ValueGeneratedOnAdd();

        builder.Property(s => s.StepOrder)
            .IsRequired()
            .HasColumnName("StepOrder");

        builder.Property(s => s.DecisionDate)
            .IsRequired(false);

        builder.Property(s => s.Observations)
            .IsRequired(false)
            .HasColumnType("varchar(max)");


        // Relaciones
        builder.HasOne(p => p.ProjectProposal)
            .WithMany(e => e.ProjectApprovalSteps)
            .HasForeignKey(p => p.ProjectProposalId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(p => p.User)
            .WithMany(e => e.ProjectApprovalSteps)
            .HasForeignKey(p => p.ApproverUserId)
            .IsRequired(false);

        builder.HasOne(p => p.ApproverRole)
            .WithMany(e => e.ProjectApprovalSteps)
            .HasForeignKey(p => p.ApproverRoleId)
            .IsRequired();

        builder.HasOne(p => p.ApprovalStatus)
            .WithMany(e => e.ProjectApprovalSteps)
            .HasForeignKey(p => p.Status)
            .IsRequired();

    }
}
