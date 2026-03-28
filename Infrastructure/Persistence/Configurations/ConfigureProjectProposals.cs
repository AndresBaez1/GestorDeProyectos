using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Infrastructure.Persistence.Configurations;

public class ProjectConfiguration : IEntityTypeConfiguration<ProjectProposal>
{
    public void Configure(EntityTypeBuilder<ProjectProposal> builder)
    {
        builder.ToTable("ProjectProposal");
        builder.Property(p => p.Id)
            .HasColumnType("uniqueidentifier")
            .HasDefaultValueSql("NEWID()");
        builder.HasKey(p => p.Id);


        // Propiedades
        builder.Property(p => p.Title)
            .IsRequired()
            .HasMaxLength(255)
            .HasColumnName("Title");

        builder.Property(p => p.Description)
            .IsRequired()
            .HasColumnType("varchar(max)");

        builder.Property(p => p.EstimatedAmount) 
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(p => p.EstimatedDuration) 
            .IsRequired();

        builder.Property(p => p.CreateAt)
            .IsRequired()
            .HasDefaultValueSql("GETDATE()") 
            .ValueGeneratedOnAdd();


        //Relaciones
        builder.HasOne(p => p.ApprovalStatus)
            .WithMany(e => e.ProjectProposals)
            .HasForeignKey(p => p.Status)
            .IsRequired() 
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.AreaNavegation)
            .WithMany(e => e.ProjectProposals) 
            .HasForeignKey(p => p.Area)
            .IsRequired() 
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.ProjectType)
            .WithMany(e => e.ProjectProposals) 
            .HasForeignKey(p => p.Type)
            .IsRequired() 
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.User)
            .WithMany(e => e.ProjectProposals)
            .HasForeignKey(p => p.CreateBy)
            .IsRequired() 
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(e => e.ProjectApprovalSteps)
            .WithOne(p => p.ProjectProposal)
            .HasForeignKey(p => p.ProjectProposalId)
            .OnDelete(DeleteBehavior.Cascade); 
    }
}
