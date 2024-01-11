using FluentValidation;
using Mediator.Net.Context;
using Microsoft.EntityFrameworkCore;
using SJ.Node.Cli.Api.Primary.Bases;
using SJ.Node.Cli.Api.Primary.Contracts;
using SJ.Node.Cli.Api.Primary.Contracts.Bases;
using SJ.Node.Cli.Api.Primary.Entities;
using SJ.Node.Cli.Api.Realization.Bases;

namespace SJ.Node.Cli.Api.Realization.Handlers.ScriptHandlers;

public class ViewScriptContentHandler : IViewScriptContentContract
{
    private readonly DbSet<Script> scriptSet;
    private readonly ICurrent<User> currentUser;

    public ViewScriptContentHandler(DbSet<Script> scriptSet, ICurrent<User> currentUser)
    {
        this.scriptSet = scriptSet;
        this.currentUser = currentUser;
    }

    public async Task<ViewScriptContentResponse> Handle(IReceiveContext<ViewScriptContentRequest> context,
        CancellationToken cancellationToken)
    {
        var script = await scriptSet.FirstOrDefaultAsync(e => e.Id == context.Message.ScriptId, cancellationToken);
        if (script is null)
        {
            throw new BusinessException($"脚本'{context.Message.ScriptId}'不存在", BusinessExceptionTypeEnum.DataNull);
        }

        var currentId = await currentUser.GetCurrentUserIdAsync();
        if (script.CreatedBy != currentId)
        {
            if (!script.IsPublic)
            {
                throw new BusinessException($"脚本'{context.Message.ScriptId}'不存在", BusinessExceptionTypeEnum.DataNull);
            }

            if (!script.AllowOthersViewContent)
            {
                throw new BusinessException($"脚本'{context.Message.ScriptId}'的发布者不允许他人查看内容",
                    BusinessExceptionTypeEnum.DataStatus);
            }
        }

        return new ViewScriptContentResponse()
        {
            Content = script.Content
        };
    }

    public void Validate(ContractValidator<ViewScriptContentRequest> validator)
    {
        validator.RuleFor(e => e.ScriptId)
            .NotEmpty();
    }

    public void Test(TestContext<ViewScriptContentRequest, ViewScriptContentResponse> context)
    {
        throw new NotImplementedException();
    }
}