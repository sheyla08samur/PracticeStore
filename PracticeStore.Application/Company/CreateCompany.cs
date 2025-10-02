using MediatR;

namespace ps.Company;

public sealed record CreateCompany(string Name, string Sku, decimal Price, int Stock) : IRequest<int>;
