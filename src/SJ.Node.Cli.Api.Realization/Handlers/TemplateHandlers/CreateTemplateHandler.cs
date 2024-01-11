using FluentValidation;
using Mediator.Net.Context;
using Microsoft.EntityFrameworkCore;
using SJ.Node.Cli.Api.Primary.Bases;
using SJ.Node.Cli.Api.Primary.Contracts;
using SJ.Node.Cli.Api.Primary.Contracts.Bases;
using SJ.Node.Cli.Api.Primary.Entities;
using SJ.Node.Cli.Api.Realization.Bases;

namespace SJ.Node.Cli.Api.Realization.Handlers.TemplateHandlers;

public class CreateTemplateHandler : ICreateTemplateContract
{
    private readonly DbSet<Template> templateSet;
    private readonly IAgileMapper mapper;
    private readonly ICurrent<User> currentUser;

    public void Validate(ContractValidator<CreateTemplateCommand> validator)
    {
        validator.RuleFor(e => e.Name)
            .NotEmpty();

        validator.RuleFor(e => e.GitUrl)
            .NotEmpty();
    }

    public void Test(TestContext<CreateTemplateCommand> context)
    {
        throw new NotImplementedException();
    }

    public CreateTemplateHandler(DbSet<Template> templateSet, IAgileMapper mapper, ICurrent<User> currentUser)
    {
        this.templateSet = templateSet;
        this.mapper = mapper;
        this.currentUser = currentUser;
    }

    public async Task Handle(IReceiveContext<CreateTemplateCommand> context, CancellationToken cancellationToken)
    {
        var userId = await currentUser.GetCurrentUserIdAsync();
        var temp = await templateSet.FirstOrDefaultAsync(e => e.CreatedBy == userId && e.Name == context.Message.Name,
            cancellationToken);
        if (temp is not null)
        {
            throw new BusinessException($"已存在名为'{context.Message.Name}'的模板", BusinessExceptionTypeEnum.DataStatus);
        }

        var newTemplate = mapper.Map<CreateTemplateCommand, Template>(context.Message);
        newTemplate.CreatedBy = userId;
        await templateSet.AddAsync(newTemplate, cancellationToken);
    }
}