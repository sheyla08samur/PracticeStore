using MediatR;

namespace ps.AppEntity;

public sealed record CreateRegion(string Name, string Sku, decimal Price, int Stock) : IRequest<int>;
