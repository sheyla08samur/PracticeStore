using ps.Entities;
//using ps.ValueObjects;

namespace ps.Abstractions;

public interface ICompanyRepository
{
    Task<Company?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Company>> GetPagedAsync(int page,int size,string? q, CancellationToken ct = default);
    Task<int> CountAsync(string? q, CancellationToken ct = default);
    Task AddAsync(Company company, CancellationToken ct = default);
    Task UpdateAsync(Company company, CancellationToken ct = default);
    Task RemoveAsync(Company company, CancellationToken ct = default);
}