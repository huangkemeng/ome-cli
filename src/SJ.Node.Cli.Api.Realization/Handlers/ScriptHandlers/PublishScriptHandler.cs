using FluentValidation;
using Mediator.Net.Context;
using Microsoft.EntityFrameworkCore;
using SJ.Node.Cli.Api.Primary.Bases;
using SJ.Node.Cli.Api.Primary.Contracts;
using SJ.Node.Cli.Api.Primary.Contracts.Bases;
using SJ.Node.Cli.Api.Primary.Entities;
using SJ.Node.Cli.Api.Realization.Bases;

namespace SJ.Node.Cli.Api.Realization.Handlers.ScriptHandlers;

public class PublishScriptHandler : IPublishScriptContract
{
    private readonly DbSet<Script> scriptSet;
    private readonly ICurrent<User> currentUser;

    public PublishScriptHandler(DbSet<Script> scriptSet, ICurrent<User> currentUser)
    {
        this.scriptSet = scriptSet;
        this.currentUser = currentUser;
    }

    public async Task Handle(IReceiveContext<PublishScriptCommand> context, CancellationToken cancellationToken)
    {
        var userId = await currentUser.GetCurrentUserIdAsync();
        var script = await scriptSet.FirstOrDefaultAsync(e => e.CreatedBy == userId && e.Id == context.Message.ScriptId,
            cancellationToken);
        if (script is null)
        {
            throw new BusinessException($"脚本'{context.Message.ScriptId}'不存在", BusinessExceptionTypeEnum.DataNull);
        }

        script.IsPublic = context.Message.IsPublish;
        script.AllowOthersViewContent = context.Message.AllowOthersViewContent;
        script.UpdatedBy = userId;
        script.UpdatedOn = DateTimeOffset.Now;
    }

    public void Validate(ContractValidator<PublishScriptCommand> validator)
    {
        validator.RuleFor(e => e.ScriptId)
            .NotEmpty();
    }

    public void Test(TestContext<PublishScriptCommand> context)
    {
        throw new NotImplementedException();
    }
}