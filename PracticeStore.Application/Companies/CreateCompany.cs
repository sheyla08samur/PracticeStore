using MediatR;

namespace ps.AppEntity;

public sealed record CreateCompany(string Name, string Sku, decimal Price, int Stock) : IRequest<int>;
