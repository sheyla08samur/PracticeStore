using System;
using ps.Abstractions;
using ps.Entities;
using ps.ValueObjects;
using MediatR;

namespace ps.Branch;

public sealed class CreateBranchHandler(IBranchRepository repo) : IRequestHandler<CreateBranch, int>
{
}