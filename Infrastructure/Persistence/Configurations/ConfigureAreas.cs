using Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;


namespace Infrastructure.Persistence.Configurations;

public class AreaConfig : IEntityTypeConfiguration<Area>
{
    public void Configure(EntityTypeBuilder<Area> builder)
    {
        builder.ToTable("Area");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedOnAdd();


        // Propiedades
        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(25);

        // Relaciones
        builder.HasMany(e => e.ProjectProposals)
            .WithOne(p => p.AreaNavegation)
            .HasForeignKey(p => p.Area)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(e => e.ApprovalRules)
            .WithOne(p => p.AreaNavegation)
            .HasForeignKey(p => p.Area)
            .OnDelete(DeleteBehavior.Restrict);
    }
}