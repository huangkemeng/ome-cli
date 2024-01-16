using FluentValidation;
using Mediator.Net.Context;
using Microsoft.EntityFrameworkCore;
using SJ.Node.Cli.Api.Primary.Bases;
using SJ.Node.Cli.Api.Primary.Contracts;
using SJ.Node.Cli.Api.Primary.Contracts.Bases;
using SJ.Node.Cli.Api.Primary.Entities;
using SJ.Node.Cli.Api.Realization.Bases;

namespace SJ.Node.Cli.Api.Realization.Handlers.TemplateHandlers;

public class UpdateTemplateHandler : IUpdateTemplateContract
{
    private readonly ICurrent<User> currentUser;
    private readonly DbSet<Template> templateSet;

    public UpdateTemplateHandler(ICurrent<User> currentUser, DbSet<Template> templateSet)
    {
        this.currentUser = currentUser;
        this.templateSet = templateSet;
    }

    public async Task Handle(IReceiveContext<UpdateTemplateCommand> context, CancellationToken cancellationToken)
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
            throw new BusinessException("不允许编辑已上架的模板，请先下架", BusinessExceptionTypeEnum.DataStatus);
        }

        var duplicatedName = await templateSet.AnyAsync(
            e => e.CreatedBy == userId && e.Name == context.Message.Name && e.Id != context.Message.TemplateId,
            cancellationToken);

        if (duplicatedName)
        {
            throw new BusinessException($"已经存在名为'{context.Message.Name}'的模板");
        }

        template.UpdatedBy = userId;
        template.UpdatedOn = DateTimeOffset.Now;
        template.Name = context.Message.Name;
        template.GitUrl = context.Message.GitUrl;
        template.Replaced = context.Message.Replaced;
        template.Label = context.Message.Label;
    }

    public void Validate(ContractValidator<UpdateTemplateCommand> validator)
    {
        validator.RuleFor(e => e.TemplateId)
            .NotEmpty();

        validator.RuleFor(e => e.Name)
            .NotEmpty();

        validator.RuleFor(e => e.GitUrl)
            .NotEmpty();
    }

    public void Test(TestContext<UpdateTemplateCommand> context)
    {
        throw new NotImplementedException();
    }
}