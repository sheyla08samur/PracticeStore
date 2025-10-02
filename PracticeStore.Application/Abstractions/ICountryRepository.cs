using ps.Entities;
//using ps.ValueObjects;

namespace ps.Abstractions;

public interface ICountryRepository
{
    Task<Country?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Country>> GetPagedAsync(int page,int size,string? q, CancellationToken ct = default);
    Task<int> CountAsync(string? q, CancellationToken ct = default);
    Task AddAsync(Country country, CancellationToken ct = default);
    Task UpdateAsync(Country country, CancellationToken ct = default);
    Task RemoveAsync(Country country, CancellationToken ct = default);
}