
using Domain.Interfaces;

using Microsoft.EntityFrameworkCore.Storage;

namespace Infrastructure.Persistence
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private IDbContextTransaction _transaction;

        // Repositorios concretos
        public IProjectProposalRepository ProjectProposals { get; }
        public IProjectApprovalStepRepository ApprovalSteps { get; }
        public IApprovalStatusRepository ApprovalStatuses { get; }
        public IAreaRepository Areas { get; }
        public IProjectTypeRepository ProjectTypes { get; }
        public IUserRepository Users { get; }
        public IApprovalRuleRepository ApprovalRules { get; }

        public UnitOfWork(
            AppDbContext context,
            IProjectProposalRepository projectProposalRepository,
            IProjectApprovalStepRepository approvalStepRepository,
            IAreaRepository areaRepository,
            IProjectTypeRepository projectTypeRepository,
            IApprovalStatusRepository approvalStatusRepository,
            IUserRepository userRepository,
            IApprovalRuleRepository approvalRuleRepository)
        {
            _context = context;

            ProjectProposals = projectProposalRepository;
            ApprovalSteps = approvalStepRepository;
            Areas = areaRepository;
            ProjectTypes = projectTypeRepository;
            ApprovalStatuses = approvalStatusRepository;
            Users = userRepository;
            ApprovalRules = approvalRuleRepository;
        }

        public async Task BeginTransactionAsync()
        {
            if (_transaction == null)
                _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitAsync()
        {
            await _context.SaveChangesAsync();
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task RollbackAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();
        }
    }
}