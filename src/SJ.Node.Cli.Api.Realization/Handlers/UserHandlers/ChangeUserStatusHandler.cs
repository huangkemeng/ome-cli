using FluentValidation;
using Mediator.Net.Context;
using Microsoft.EntityFrameworkCore;
using SJ.Node.Cli.Api.Primary.Bases;
using SJ.Node.Cli.Api.Primary.Contracts;
using SJ.Node.Cli.Api.Primary.Contracts.Bases;
using SJ.Node.Cli.Api.Primary.Entities;
using SJ.Node.Cli.Api.Realization.Bases;

namespace SJ.Node.Cli.Api.Realization.Handlers.UserHandlers;

public class ChangeUserStatusHandler : IChangeUserStatusContract
{
    private readonly DbSet<User> userSet;
    private readonly ICurrent<User> currentUser;

    public ChangeUserStatusHandler(DbSet<User> userSet, ICurrent<User> currentUser)
    {
        this.userSet = userSet;
        this.currentUser = currentUser;
    }


    public void Test(TestContext<ChangeUserStatusCommand> context)
    {
        throw new NotImplementedException();
    }

    public async Task Handle(IReceiveContext<ChangeUserStatusCommand> context, CancellationToken cancellationToken)
    {
        var currentId = await currentUser.GetCurrentUserIdAsync();
        var current = await userSet.FirstOrDefaultAsync(e => e.Id == currentId, cancellationToken);
        if (current == null || !"matt.h".Equals(current.Username, StringComparison.OrdinalIgnoreCase))
        {
            throw new BusinessException("您无权限进行此项操作", BusinessExceptionTypeEnum.Forbidden);
        }

        var existedUser =
            await userSet.FirstOrDefaultAsync(e => e.Username == context.Message.Username, cancellationToken);
        if (existedUser is not null)
        {
            existedUser.Enable = context.Message.Enable;
        }
    }

    public void Validate(ContractValidator<ChangeUserStatusCommand> validator)
    {
        validator.RuleFor(e => e.Username)
            .NotEmpty();
    }
}