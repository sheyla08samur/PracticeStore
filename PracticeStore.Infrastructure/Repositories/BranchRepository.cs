using System;
using ps.Persistence;
using ps.Entities;
using ps.Abstractions;
using Microsoft.EntityFrameworkCore;
namespace ps.Repositories;

public sealed class BranchRepository : IBranchRepository
{
    private readonly AppDbContext db;
    public BranchRepository(AppDbContext db) => this.db = db;

    public async Task<IEnumerable<Branch>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Branches
            .Include(b => b.City)
            .ThenInclude(c => c.Region)
            .ThenInclude(r => r.Country)
            .Include(b => b.Company)
            .ToListAsync(cancellationToken);
    }

    public async Task<Branch?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await db.Branches.Include(b => b.City)
            .ThenInclude(c => c.Region)
            .ThenInclude(r => r.Country)
            .Include(b => b.Company)
            .FirstOrDefaultAsync(b => b.Id == id, ct);
    }

    public async Task<Branch> AddAsync(Branch branch, CancellationToken ct = default)
    {
        db.Branches.Add(branch);
        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Branch branch, CancellationToken ct = default)
    {
        db.Branches.Update(branch);
        await db.SaveChangesAsync(ct);
    }

    public async Task RemoveAsync(Branch branch, CancellationToken ct = default)
    {
        db.Branches.Remove(branch);
        await db.SaveChangesAsync(ct);
    }
}
