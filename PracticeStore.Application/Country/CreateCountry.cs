using MediatR;

namespace ps.Country;

public sealed record CreateCountry(string Name, string Sku, decimal Price, int Stock) : IRequest<int>;
