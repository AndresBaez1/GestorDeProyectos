using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Data
{
    public class ApproverRoleData : IEntityTypeConfiguration<ApproverRole>
    {
        public void Configure(EntityTypeBuilder<ApproverRole> builder)
        {
            builder.HasData(
                new ApproverRole
                {
                    Id = 1,
                    Name = "Líder de Área"
                },
                new ApproverRole
                {
                    Id = 2,
                    Name = "Gerente"
                },
                new ApproverRole
                {
                    Id = 3,
                    Name = "Director"
                },
                new ApproverRole
                {
                    Id = 4,
                    Name = "Comité Técnico"
                }
            );
        }
    }
}