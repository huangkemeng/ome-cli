using FluentValidation;
using Mediator.Net.Context;
using Microsoft.EntityFrameworkCore;
using SJ.Node.Cli.Api.Primary.Contracts;
using SJ.Node.Cli.Api.Primary.Contracts.Bases;
using SJ.Node.Cli.Api.Primary.Entities;
using SJ.Node.Cli.Api.Realization.Bases;

namespace SJ.Node.Cli.Api.Realization.Handlers.TemplateHandlers;

public class CreateTemplateHandler : ICreateTemplateContract
{
    private readonly DbSet<Template> templateSet;
    private readonly IAgileMapper mapper;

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

    public CreateTemplateHandler(DbSet<Template> templateSet, IAgileMapper mapper)
    {
        this.templateSet = templateSet;
        this.mapper = mapper;
    }

    public async Task Handle(IReceiveContext<CreateTemplateCommand> context, CancellationToken cancellationToken)
    {
        var newTemplate = mapper.Map<CreateTemplateCommand, Template>(context.Message);
        await templateSet.AddAsync(newTemplate, cancellationToken);
    }
}