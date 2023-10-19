using Mediator.Net.Context;
using Microsoft.EntityFrameworkCore;
using SJ.Node.Cli.Api.Primary.Contracts;
using SJ.Node.Cli.Api.Primary.Contracts.Bases;
using SJ.Node.Cli.Api.Primary.Entities;

namespace SJ.Node.Cli.Api.Realization.Handlers.TemplateHandlers;

public class GetTemplateListHandler : IGetTemplateListContract
{
    private readonly DbSet<Template> templateSet;

    public void Validate(ContractValidator<GetTemplateListRequest> validator)
    {
    }

    public void Test(TestContext<GetTemplateListRequest, GetTemplateListResponse> context)
    {
        throw new NotImplementedException();
    }

    public GetTemplateListHandler(DbSet<Template> templateSet)
    {
        this.templateSet = templateSet;
    }

    public async Task<GetTemplateListResponse> Handle(IReceiveContext<GetTemplateListRequest> context,
        CancellationToken cancellationToken)
    {
        var list = await templateSet.ToListAsync(cancellationToken);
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