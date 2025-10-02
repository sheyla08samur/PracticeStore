using MediatR;

namespace ps.City;

public sealed record CreateCity(string Name, string Sku, decimal Price, int Stock) : IRequest<int>;
