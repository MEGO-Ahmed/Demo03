using Demo03.Data;
using Demo03.Models;
using Microsoft.EntityFrameworkCore;

namespace Demo03.Repositories;

public class PlanRepository : IPlanRepository
{
    private readonly AppDbContext _context;

    public PlanRepository(AppDbContext context)
    {
        _context = context;
    }

    public IQueryable<Plan> GetAllPlans()
    {
        return _context.Plans.AsNoTracking();
    }

    public Task<Plan?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _context.Plans.FirstOrDefaultAsync(plan => plan.Id == id, cancellationToken);
    }

    public async Task AddAsync(Plan plan, CancellationToken cancellationToken = default)
    {
        await _context.Plans.AddAsync(plan, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Plan plan, CancellationToken cancellationToken = default)
    {
        _context.Plans.Update(plan);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
