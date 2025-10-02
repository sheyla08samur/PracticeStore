using MediatR;

namespace ps.AppEntity;

public sealed record CreateCity(string Name, string Sku, decimal Price, int Stock) : IRequest<int>;
