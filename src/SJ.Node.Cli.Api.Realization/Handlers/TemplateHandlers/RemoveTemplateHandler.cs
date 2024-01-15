using FluentValidation;
using Mediator.Net.Context;
using Microsoft.EntityFrameworkCore;
using SJ.Node.Cli.Api.Primary.Bases;
using SJ.Node.Cli.Api.Primary.Contracts;
using SJ.Node.Cli.Api.Primary.Contracts.Bases;
using SJ.Node.Cli.Api.Primary.Entities;
using SJ.Node.Cli.Api.Realization.Bases;

namespace SJ.Node.Cli.Api.Realization.Handlers.TemplateHandlers;

public class RemoveTemplateHandler : IRemoveTemplateContract
{
    private readonly DbSet<Template> templateSet;
    private readonly ICurrent<User> currentUser;

    public RemoveTemplateHandler(DbSet<Template> templateSet, ICurrent<User> currentUser)
    {
        this.templateSet = templateSet;
        this.currentUser = currentUser;
    }

    public async Task Handle(IReceiveContext<RemoveTemplateCommand> context, CancellationToken cancellationToken)
    {
        var userId = await currentUser.GetCurrentUserIdAsync();
        var template = await templateSet.FirstOrDefaultAsync(
            e => e.CreatedBy == userId && e.Id == context.Message.TemplateId,
            cancellationToken);

        if (template is null)
        {
            throw new BusinessException($"模板‘{context.Message.TemplateId}’不存在", BusinessExceptionTypeEnum.DataNull);
        }

        if (template.IsPublic)
        {
            throw new BusinessException($"不允许删除已上架的模板，请先下架", BusinessExceptionTypeEnum.DataStatus);
        }

        templateSet.Remove(template);
    }

    public void Validate(ContractValidator<RemoveTemplateCommand> validator)
    {
        validator.RuleFor(e => e.TemplateId)
            .NotEmpty();
    }

    public void Test(TestContext<RemoveTemplateCommand> context)
    {
        throw new NotImplementedException();
    }
}