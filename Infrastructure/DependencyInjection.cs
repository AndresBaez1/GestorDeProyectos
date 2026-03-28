using Application.Interfaces;
using Application.Services;
using Domain.Interfaces;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // 1. Base de Datos
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        // 2. Servicios de Infraestructura/Aplicación
        services.AddScoped<IMetadataService, MetadataService>();
        services.AddScoped<IProjectProposalService, ProjectProposalService>();
        services.AddScoped<IApprovalService, ApprovalService>();
        services.AddScoped<IApprovalRuleEngine, ApprovalRuleEngine>();

        // 3. Repositorios
        services.AddScoped<IProjectProposalRepository, ProjectProposalRepository>();
        services.AddScoped<IAreaRepository, AreaRepository>();
        services.AddScoped<IProjectTypeRepository, ProjectTypeRepository>();
        services.AddScoped<IApproverRoleRepository, ApproverRoleRepository>();
        services.AddScoped<IProjectApprovalStepRepository, ProjectApprovalStepRepository>();
        services.AddScoped<IApprovalStatusRepository, ApprovalStatusRepository>();
        services.AddScoped<IApprovalRuleRepository, ApprovalRuleRepository>();
        services.AddScoped<IUserRepository, UserRepository>();

        // 4. Unit of Work
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}

