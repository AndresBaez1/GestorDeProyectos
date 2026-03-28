using Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Configurations;

public class ApprovalStatusConfig : IEntityTypeConfiguration<ApprovalStatus>
{
    public void Configure(EntityTypeBuilder<ApprovalStatus> builder)
    {
        builder.ToTable("ApprovalStatus");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedOnAdd();


        // Propiedades
        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(25);


        //Relaciones
        builder.HasMany(e => e.ProjectProposals)
                .WithOne(p => p.ApprovalStatus)
                .HasForeignKey(p => p.Status)
                .OnDelete(DeleteBehavior.Restrict);


        builder.HasMany(e => e.ProjectApprovalSteps)
                  .WithOne(p => p.ApprovalStatus)
                  .HasForeignKey(p => p.Status)
                  .OnDelete(DeleteBehavior.Restrict);
    }
}
