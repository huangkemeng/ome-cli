using FluentValidation;
using Mediator.Net.Context;
using Microsoft.EntityFrameworkCore;
using SJ.Node.Cli.Api.Primary.Bases;
using SJ.Node.Cli.Api.Primary.Contracts;
using SJ.Node.Cli.Api.Primary.Contracts.Bases;
using SJ.Node.Cli.Api.Primary.Entities;
using SJ.Node.Cli.Api.Realization.Bases;

namespace SJ.Node.Cli.Api.Realization.Handlers.ScriptHandlers;

public class GetSingleScriptDetailHandler : IGetSingleScriptDetailContract
{
    private readonly DbSet<Script> scriptSet;
    private readonly ICurrent<User> currentUser;

    public GetSingleScriptDetailHandler(DbSet<Script> scriptSet, ICurrent<User> currentUser)
    {
        this.scriptSet = scriptSet;
        this.currentUser = currentUser;
    }

    public async Task<GetSingleScriptDetailResponse> Handle(IReceiveContext<GetSingleScriptDetailRequest> context,
        CancellationToken cancellationToken)
    {
        var userId = await currentUser.GetCurrentUserIdAsync();
        var script = await scriptSet.FirstOrDefaultAsync(e => e.CreatedBy == userId && e.Id == context.Message.ScriptId,
            cancellationToken);
        if (script is null)
        {
            throw new BusinessException($"脚本‘{context.Message.ScriptId}’不存在", BusinessExceptionTypeEnum.DataNull);
        }

        return new GetSingleScriptDetailResponse()
        {
            Id = script.Id,
            IsPublic = script.IsPublic,
            Content = script.Content,
            Label = script.Label,
            Name = script.Name,
            Language = script.Language,
            Platform = script.Platform
        };
    }

    public void Validate(ContractValidator<GetSingleScriptDetailRequest> validator)
    {
        validator.RuleFor(e => e.ScriptId)
            .NotEmpty();
    }

    public void Test(TestContext<GetSingleScriptDetailRequest, GetSingleScriptDetailResponse> context)
    {
        throw new NotImplementedException();
    }
}