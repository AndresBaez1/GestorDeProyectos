using Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;


namespace Infrastructure.Persistence.Configurations;

public class ApprovalRuleConfig : IEntityTypeConfiguration<ApprovalRule>
{
    public void Configure(EntityTypeBuilder<ApprovalRule> builder)
    {
        builder.ToTable("ApprovalRule");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedOnAdd();


        // Propiedades
        builder.Property(p => p.MinAmount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(p => p.MaxAmount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(p => p.StepOrder)
            .IsRequired();


        // Relaciones
        builder.HasOne(p => p.AreaNavegation)
            .WithMany(e => e.ApprovalRules)
            .HasForeignKey(p => p.Area)
            .IsRequired(false);

        builder.HasOne(p => p.ProjectType)
            .WithMany(e => e.ApprovalRules)
            .HasForeignKey(p => p.Type)
            .IsRequired(false);

        builder.HasOne(p => p.ApproverRole)
            .WithMany(e => e.ApprovalRules)
            .HasForeignKey(p => p.ApproverRoleId)
            .IsRequired();

    }
}
