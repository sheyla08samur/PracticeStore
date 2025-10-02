using MediatR;

namespace ps.Region;

public sealed record CreateRegion(string Name, string Sku, decimal Price, int Stock) : IRequest<int>;
