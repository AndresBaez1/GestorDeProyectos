using Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;


namespace Infrastructure.Persistence.Configurations;

public class UserConfig : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("User");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id)
               .HasColumnType("int") 
               .ValueGeneratedNever();

        // Propiedades
        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(25);

        builder.Property(p => p.Email)
            .IsRequired()
            .HasMaxLength(100);          


        // Relaciones
        builder.HasOne(p => p.ApproverRole)
            .WithMany(e => e.Users)
            .HasForeignKey(p => p.Role)
            .IsRequired();

        builder.HasMany(e => e.ProjectProposals)
            .WithOne(p => p.User)
            .HasForeignKey(p => p.CreateBy)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(e => e.ProjectApprovalSteps)
            .WithOne(p => p.User)
            .HasForeignKey(p => p.ApproverUserId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);
    }
}

