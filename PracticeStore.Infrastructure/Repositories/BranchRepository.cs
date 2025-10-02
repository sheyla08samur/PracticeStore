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

    public async Task<Branch?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await db.Branches.Include(b => b.City)
            .ThenInclude(c => c.Region)
            .ThenInclude(r => r.Country)
            .Include(b => b.Company)
            .FirstOrDefaultAsync(b => b.Id == id, ct);
    }

    public async Task AddAsync(Branch branch, CancellationToken ct = default)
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

    public async Task<IReadOnlyList<Branch>> GetPagedAsync(int page, int pageSize, string? search = null, CancellationToken ct = default)
    {
        var query = db.Branches.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpper();
            query = query.Where(p =>
                p.Name.ToUpper().Contains(term) ||        }

        return await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
    }

    public Task<int> CountAsync(string? search = null, CancellationToken ct = default)
    {
        var query = db.Products.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpper();
            query = query.Where(p =>
                p.Name.ToUpper().Contains(term) ||
                p.Sku.Value.ToUpper().Contains(term));
        }
        return query.CountAsync(ct);
    }
    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct = default)
    {
        return await db.Products
            .AsNoTracking()
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(ct);
    }

//------------------------------------------------------------------------------------------------


    private readonly AppDbContext _context;

    public BranchRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Branch>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Branches
            .Include(b => b.City)
            .ThenInclude(c => c.Region)
            .ThenInclude(r => r.Country)
            .Include(b => b.Company)
            .ToListAsync(cancellationToken);
    }

    public async Task<Branch?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Branches
            .Include(b => b.City)
            .ThenInclude(c => c.Region)
            .ThenInclude(r => r.Country)
            .Include(b => b.Company)
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
    }

    public async Task<Branch> AddAsync(Branch branch, CancellationToken cancellationToken = default)
    {
        _context.Branches.Add(branch);
        await _context.SaveChangesAsync(cancellationToken);
        return branch;
    }

    public async Task<Branch> UpdateAsync(Branch branch, CancellationToken cancellationToken = default)
    {
        _context.Branches.Update(branch);
        await _context.SaveChangesAsync(cancellationToken);
        return branch;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var branch = await _context.Branches.FindAsync(id);
        if (branch != null)
        {
            _context.Branches.Remove(branch);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<IEnumerable<Branch>> GetByCompanyIdAsync(int companyId, CancellationToken cancellationToken = default)
    {
        return await _context.Branches
            .Include(b => b.City)
            .ThenInclude(c => c.Region)
            .ThenInclude(r => r.Country)
            .Where(b => b.CompanyId == companyId)
            .ToListAsync(cancellationToken);
    }
    

}