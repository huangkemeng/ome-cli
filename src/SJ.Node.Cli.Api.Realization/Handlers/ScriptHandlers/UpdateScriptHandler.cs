using FluentValidation;
using Mediator.Net.Context;
using Microsoft.EntityFrameworkCore;
using SJ.Node.Cli.Api.Primary.Bases;
using SJ.Node.Cli.Api.Primary.Contracts;
using SJ.Node.Cli.Api.Primary.Contracts.Bases;
using SJ.Node.Cli.Api.Primary.Entities;
using SJ.Node.Cli.Api.Realization.Bases;

namespace SJ.Node.Cli.Api.Realization.Handlers.ScriptHandlers;

public class UpdateScriptHandler : IUpdateScriptContract
{
    private readonly DbSet<Script> scriptSet;
    private readonly ICurrent<User> currentUser;

    public UpdateScriptHandler(DbSet<Script> scriptSet, ICurrent<User> currentUser)
    {
        this.scriptSet = scriptSet;
        this.currentUser = currentUser;
    }

    public async Task Handle(IReceiveContext<UpdateScriptCommand> context, CancellationToken cancellationToken)
    {
        var userId = await currentUser.GetCurrentUserIdAsync();
        var script = await scriptSet.FirstOrDefaultAsync(e => e.CreatedBy == userId && e.Id == context.Message.ScriptId,
            cancellationToken);

        if (script is null)
        {
            throw new BusinessException($"脚本‘{context.Message.ScriptId}’不存在", BusinessExceptionTypeEnum.DataNull);
        }

        if (script.IsPublic)
        {
            throw new BusinessException("不允许编辑已上架的脚本，请先下架", BusinessExceptionTypeEnum.DataStatus);
        }

        var duplicatedName = await scriptSet.AnyAsync(
            e => e.CreatedBy == userId && e.Name == context.Message.Name && e.Id != context.Message.ScriptId,
            cancellationToken);

        if (duplicatedName)
        {
            throw new BusinessException($"已经存在名为'{context.Message.Name}'的脚本");
        }

        script.UpdatedBy = userId;
        script.UpdatedOn = DateTimeOffset.Now;
        script.Name = context.Message.Name;
        script.Content = context.Message.Content;
        script.Platform = context.Message.Platform;
        script.Label = context.Message.Label;
        script.Language = context.Message.Language;
    }

    public void Validate(ContractValidator<UpdateScriptCommand> validator)
    {
        validator.RuleFor(e => e.ScriptId)
            .NotEmpty();

        validator.RuleFor(e => e.Name)
            .NotEmpty();

        validator.RuleFor(e => e.Content)
            .NotEmpty();
    }

    public void Test(TestContext<UpdateScriptCommand> context)
    {
        throw new NotImplementedException();
    }
}