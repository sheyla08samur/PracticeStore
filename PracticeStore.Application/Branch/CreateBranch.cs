using MediatR;

namespace ps.Branch;

public sealed record CreateBranch(string Name, string Sku, decimal Price, int Stock) : IRequest<int>;
