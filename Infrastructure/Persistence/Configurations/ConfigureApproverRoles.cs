using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Infrastructure.Persistence.Configurations;

public class ApproverRoleConfiguration : IEntityTypeConfiguration<ApproverRole>
{
    public void Configure(EntityTypeBuilder<ApproverRole> builder)
    { 
        builder.ToTable("ApproverRole");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedOnAdd();


        // Propiedades
        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(25);

        // Relaciones
        builder.HasMany(e => e.ProjectApprovalSteps)
            .WithOne(p => p.ApproverRole)
            .HasForeignKey(p => p.ApproverRoleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(e => e.ApprovalRules)
            .WithOne(p => p.ApproverRole)
            .HasForeignKey(p => p.ApproverRoleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(e => e.Users)
            .WithOne(p => p.ApproverRole)
            .HasForeignKey(p => p.Role)
            .OnDelete(DeleteBehavior.Restrict);

    }
}
