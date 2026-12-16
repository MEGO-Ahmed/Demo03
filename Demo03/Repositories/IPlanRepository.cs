using Demo03.Models;

namespace Demo03.Repositories;

public interface IPlanRepository
{
    IQueryable<Plan> GetAllPlans();
    Task<Plan?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task AddAsync(Plan plan, CancellationToken cancellationToken = default);
    Task UpdateAsync(Plan plan, CancellationToken cancellationToken = default);
}
