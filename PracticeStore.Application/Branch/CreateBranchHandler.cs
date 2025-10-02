using System;
using ps.Abstractions;
using ps.Entities;
using MediatR;

namespace ps.AppEntity;

public sealed class CreateBranchHandler(IBranchRepository repo) : IRequestHandler<CreateBranch, int>
{
    public async Task<int> Handle(CreateBranch request, CancellationToken ct)
    {
        var branch = new Company {Name = request.Name, Niu = request.Niu, Address = request.Address, Email = request.Email, CityId = request.City };

        await repo.AddAsync(branch, ct);
        return branch.Id;
    }
}