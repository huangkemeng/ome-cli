using Mediator.Net.Context;
using Microsoft.EntityFrameworkCore;
using SJ.Node.Cli.Api.Primary.Bases;
using SJ.Node.Cli.Api.Primary.Contracts;
using SJ.Node.Cli.Api.Primary.Contracts.Bases;
using SJ.Node.Cli.Api.Primary.Entities;

namespace SJ.Node.Cli.Api.Realization.Handlers.ScriptHandlers;

public class GetScriptListHandler : IGetScriptListContract
{
    private readonly DbSet<Script> scriptSet;
    private readonly ICurrent<User> currentUser;

    public void Validate(ContractValidator<GetScriptListRequest> validator)
    {
    }

    public void Test(TestContext<GetScriptListRequest, GetScriptListResponse> context)
    {
        throw new NotImplementedException();
    }

    public GetScriptListHandler(DbSet<Script> scriptSet, ICurrent<User> currentUser)
    {
        this.scriptSet = scriptSet;
        this.currentUser = currentUser;
    }

    public async Task<GetScriptListResponse> Handle(IReceiveContext<GetScriptListRequest> context,
        CancellationToken cancellationToken)
    {
        var currentId = await currentUser.GetCurrentUserIdAsync();
        var query = scriptSet.AsQueryable();
        if (context.Message.OnlyMine)
        {
            query = query.Where(e => e.CreatedBy == currentId);
        }
        else
        {
            query = query.Where(e => e.CreatedBy == currentId || e.IsPublic);
        }

        var list = await query.ToListAsync(cancellationToken);
        return new GetScriptListResponse()
        {
            List = list.Select(e => new GetScriptListInnerScriptDto
                {
                    Content = !e.AllowOthersViewContent && e.CreatedBy != currentId ? string.Empty : e.Content,
                    Name = e.Name,
                    Id = e.Id,
                    Label = e.Label,
                    Platform = e.Platform,
                    IsPublic = e.IsPublic,
                    AllowOthersViewContent = e.AllowOthersViewContent,
                    Language = e.Language,
                    IsMine = currentId == e.CreatedBy
                })
                .ToList()
        };
    }
}