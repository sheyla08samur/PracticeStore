using MediatR;

namespace ps.AppEntity;

public sealed record CreateBranch(string Name, string Niu, string Address, string Email, int City) : IRequest<int>;
