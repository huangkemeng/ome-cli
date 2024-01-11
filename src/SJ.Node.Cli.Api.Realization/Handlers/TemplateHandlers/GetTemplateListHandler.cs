using Mediator.Net.Context;
using Microsoft.EntityFrameworkCore;
using SJ.Node.Cli.Api.Primary.Bases;
using SJ.Node.Cli.Api.Primary.Contracts;
using SJ.Node.Cli.Api.Primary.Contracts.Bases;
using SJ.Node.Cli.Api.Primary.Entities;

namespace SJ.Node.Cli.Api.Realization.Handlers.TemplateHandlers;

public class GetTemplateListHandler : IGetTemplateListContract
{
    private readonly DbSet<Template> templateSet;
    private readonly ICurrent<User> currentUser;

    public void Validate(ContractValidator<GetTemplateListRequest> validator)
    {
    }

    public void Test(TestContext<GetTemplateListRequest, GetTemplateListResponse> context)
    {
        throw new NotImplementedException();
    }

    public GetTemplateListHandler(DbSet<Template> templateSet, ICurrent<User> currentUser)
    {
        this.templateSet = templateSet;
        this.currentUser = currentUser;
    }

    public async Task<GetTemplateListResponse> Handle(IReceiveContext<GetTemplateListRequest> context,
        CancellationToken cancellationToken)
    {
        var userId = await currentUser.GetCurrentUserIdAsync();
        var list = await templateSet.Where(e => userId == e.CreatedBy || e.IsPublic).ToListAsync(cancellationToken);
        return new GetTemplateListResponse()
        {
            List = list.Select(e => new GetTemplateListInnerTemplateDto()
                {
                    Id = e.Id,
                    Label = e.Label,
                    Name = e.Name,
                    Replaced = e.Replaced,
                    GitUrl = e.GitUrl,
                    IsPublic = e.IsPublic,
                    SetupScriptFileName = e.SetupScriptFileName
                })
                .ToList()
        };
    }
}