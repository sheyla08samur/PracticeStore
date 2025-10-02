using ps.Entities;

namespace ps.Abstractions;

public interface IRegionRepository
{
    Task<IEnumerable<Region>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Region?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Region> AddAsync(Region region, CancellationToken cancellationToken = default);
    Task<Region> UpdateAsync(Region region, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Region>> GetByRegionIdAsync(int regionId, CancellationToken cancellationToken = default);
}