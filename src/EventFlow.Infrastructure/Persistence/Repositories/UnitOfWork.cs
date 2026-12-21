using EventFlow.Application.Abstractions.Persistence;

namespace EventFlow.Infrastructure.Persistence.Repositories;

internal sealed class UnitOfWork(EventFlowDbContext dbContext) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken) =>
        dbContext.SaveChangesAsync(cancellationToken);
}
