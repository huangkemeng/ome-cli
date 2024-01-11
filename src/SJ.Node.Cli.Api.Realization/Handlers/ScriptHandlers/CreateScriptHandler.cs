using FluentValidation;
using Mediator.Net.Context;
using Microsoft.EntityFrameworkCore;
using SJ.Node.Cli.Api.Primary.Bases;
using SJ.Node.Cli.Api.Primary.Contracts;
using SJ.Node.Cli.Api.Primary.Contracts.Bases;
using SJ.Node.Cli.Api.Primary.Entities;
using SJ.Node.Cli.Api.Realization.Bases;

namespace SJ.Node.Cli.Api.Realization.Handlers.ScriptHandlers;

public class CreateScriptHandler : ICreateScriptContract
{
    private readonly DbSet<Script> scriptSet;
    private readonly IAgileMapper agileMapper;
    private readonly ICurrent<User> currentUser;

    public void Validate(ContractValidator<CreateScriptCommand> validator)
    {
        validator.RuleFor(e => e.Name)
            .NotEmpty();

        validator.RuleFor(e => e.Content)
            .NotEmpty();
    }

    public void Test(TestContext<CreateScriptCommand> context)
    {
        throw new NotImplementedException();
    }

    public CreateScriptHandler(DbSet<Script> scriptSet, IAgileMapper agileMapper, ICurrent<User> currentUser)
    {
        this.scriptSet = scriptSet;
        this.agileMapper = agileMapper;
        this.currentUser = currentUser;
    }

    public async Task Handle(IReceiveContext<CreateScriptCommand> context, CancellationToken cancellationToken)
    {
        var userId = await currentUser.GetCurrentUserIdAsync();
        var script = await scriptSet.FirstOrDefaultAsync(e => e.CreatedBy == userId && e.Name == context.Message.Name,
            cancellationToken);

        if (script is not null)
        {
            throw new BusinessException($"已经存在名为'{context.Message.Name}'的脚本");
        }

        var newScript = agileMapper.Map<CreateScriptCommand, Script>(context.Message);
        newScript.CreatedBy = userId;
        await scriptSet.AddAsync(newScript, cancellationToken);
    }
}