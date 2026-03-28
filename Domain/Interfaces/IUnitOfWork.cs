namespace Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IProjectProposalRepository ProjectProposals { get; }
    IProjectApprovalStepRepository ApprovalSteps { get; }
    IAreaRepository Areas { get; }
    IProjectTypeRepository ProjectTypes { get; }
    IApprovalStatusRepository ApprovalStatuses { get; }
    IUserRepository Users { get; }
    IApprovalRuleRepository ApprovalRules { get; }

    Task BeginTransactionAsync();
    Task CommitAsync();
    Task RollbackAsync();
    Task SaveChangesAsync();
}
