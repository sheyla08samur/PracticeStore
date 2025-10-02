using ps.Entities;
//using ps.ValueObjects;

namespace ps.Abstractions;

public interface ICityRepository
{
    Task<City?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<City>> GetPagedAsync(int page,int size,string? q, CancellationToken ct = default);
    Task<int> CountAsync(string? q, CancellationToken ct = default);
    Task AddAsync(City city, CancellationToken ct = default);
    Task UpdateAsync(City city, CancellationToken ct = default);
    Task RemoveAsync(City city, CancellationToken ct = default);
}