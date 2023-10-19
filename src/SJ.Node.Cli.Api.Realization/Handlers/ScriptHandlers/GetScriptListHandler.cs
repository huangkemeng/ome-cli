using Mediator.Net.Context;
using Microsoft.EntityFrameworkCore;
using SJ.Node.Cli.Api.Primary.Contracts;
using SJ.Node.Cli.Api.Primary.Contracts.Bases;
using SJ.Node.Cli.Api.Primary.Entities;

namespace SJ.Node.Cli.Api.Realization.Handlers.ScriptHandlers;

public class GetScriptListHandler : IGetScriptListContract
{
    private readonly DbSet<Script> scriptSet;

    public void Validate(ContractValidator<GetScriptListRequest> validator)
    {
    }

    public void Test(TestContext<GetScriptListRequest, GetScriptListResponse> context)
    {
        throw new NotImplementedException();
    }

    public GetScriptListHandler(DbSet<Script> scriptSet)
    {
        this.scriptSet = scriptSet;
    }

    public async Task<GetScriptListResponse> Handle(IReceiveContext<GetScriptListRequest> context,
        CancellationToken cancellationToken)
    {
        var list = await scriptSet.ToListAsync(cancellationToken);
        return new GetScriptListResponse()
        {
            List = list.Select(e => new GetScriptListInnerScriptDto
                {
                    Content = e.Content,
                    Name = e.Name,
                    Id = e.Id,
                    Label = e.Label,
                    Platform = e.Platform,
                    IsPublic = e.IsPublic
                })
                .ToList()
        };
    }
}