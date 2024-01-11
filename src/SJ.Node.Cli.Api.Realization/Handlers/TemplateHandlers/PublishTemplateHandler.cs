using FluentValidation;
using Mediator.Net.Context;
using Microsoft.EntityFrameworkCore;
using SJ.Node.Cli.Api.Primary.Bases;
using SJ.Node.Cli.Api.Primary.Contracts;
using SJ.Node.Cli.Api.Primary.Contracts.Bases;
using SJ.Node.Cli.Api.Primary.Entities;
using SJ.Node.Cli.Api.Realization.Bases;

namespace SJ.Node.Cli.Api.Realization.Handlers.TemplateHandlers;

public class PublishTemplateHandler : IPublishTemplateContract
{
    private readonly ICurrent<User> currentUser;
    private readonly DbSet<Template> templateSet;

    public PublishTemplateHandler(ICurrent<User> currentUser, DbSet<Template> templateSet)
    {
        this.currentUser = currentUser;
        this.templateSet = templateSet;
    }

    public async Task Handle(IReceiveContext<PublishTemplateCommand> context, CancellationToken cancellationToken)
    {
        var userId = await currentUser.GetCurrentUserIdAsync();
        var template = await templateSet.FirstOrDefaultAsync(
            e => e.CreatedBy == userId && e.Id == context.Message.TemplateId,
            cancellationToken);
        if (template is null)
        {
            throw new BusinessException($"模板'{context.Message.TemplateId}'不存在", BusinessExceptionTypeEnum.DataNull);
        }
        template.IsPublic = context.Message.IsPublish;
        template.UpdatedBy = userId;
        template.UpdatedOn = DateTimeOffset.Now;
    }

    public void Validate(ContractValidator<PublishTemplateCommand> validator)
    {
        validator.RuleFor(e => e.TemplateId)
            .NotEmpty();
    }

    public void Test(TestContext<PublishTemplateCommand> context)
    {
        throw new NotImplementedException();
    }
}