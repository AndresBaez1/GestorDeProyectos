using Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;


namespace Infrastructure.Persistence.Configurations;

public class ProjectTypeConfig : IEntityTypeConfiguration<ProjectType>
{
    public void Configure(EntityTypeBuilder<ProjectType> builder)
    {
        builder.ToTable("ProjectType");
        builder.HasKey(p => p.Id);
        builder.Property(t => t.Id).ValueGeneratedOnAdd();


        // Propiedades
        builder.Property(p =>p.Name)
            .IsRequired()
            .HasMaxLength(25);


        // Relaciones
        builder.HasMany(e => e.ProjectProposals)
            .WithOne(p => p.ProjectType)
            .HasForeignKey(p => p.Type)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(e => e.ApprovalRules)
            .WithOne(p => p.ProjectType)
            .HasForeignKey(p => p.Type)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
