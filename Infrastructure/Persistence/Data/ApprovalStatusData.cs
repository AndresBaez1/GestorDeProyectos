using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Data
{
    public class ApprovalStatusData : IEntityTypeConfiguration<ApprovalStatus>
    {
        public void Configure(EntityTypeBuilder<ApprovalStatus> builder)
        {
            
            builder.HasData(
                new ApprovalStatus
                {
                    Id = 1,
                    Name = "Pending"
                },
                new ApprovalStatus
                {
                    Id = 2,
                    Name = "Approved"
                },
                new ApprovalStatus
                {
                    Id = 3,
                    Name = "Rejected"
                },
                new ApprovalStatus
                {
                    Id = 4,
                    Name = "Observed"
                }
            );
        }
    }
}