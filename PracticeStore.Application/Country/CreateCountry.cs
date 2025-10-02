using MediatR;

namespace ps.AppEntity;

public sealed record CreateCountry(string Name, string Sku, decimal Price, int Stock) : IRequest<int>;
