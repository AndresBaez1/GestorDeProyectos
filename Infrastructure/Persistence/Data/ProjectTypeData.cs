using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistence.Data
{
    public class ProjectTypeData : IEntityTypeConfiguration<ProjectType>
    {
        public void Configure(EntityTypeBuilder<ProjectType> builder)
        {
            builder.HasData(
                new ProjectType
                {
                    Id = 1,
                    Name = "Mejora de Procesos"
                },
                new ProjectType
                {
                    Id = 2,
                    Name = "Innovación y Desarrollo"
                },
                new ProjectType
                {
                    Id = 3,
                    Name = "Infraestructura"
                },
                new ProjectType
                {
                    Id = 4,
                    Name = "Capacitación Interna"
                }
            );
        }
    }
}
