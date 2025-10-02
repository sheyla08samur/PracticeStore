using ps.Entities;
//using ps.ValueObjects;

namespace ps.Abstractions;

public interface IBranchRepository
{
    Task<Branch?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Branch>> GetPagedAsync(int page,int size,string? q, CancellationToken ct = default);
    Task<int> CountAsync(string? q, CancellationToken ct = default);
    Task AddAsync(Branch branch, CancellationToken ct = default);
    Task UpdateAsync(Branch branch, CancellationToken ct = default);
    Task RemoveAsync(Branch branch, CancellationToken ct = default);
}