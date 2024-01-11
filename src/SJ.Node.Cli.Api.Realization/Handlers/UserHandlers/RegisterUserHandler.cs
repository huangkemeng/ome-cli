using FluentValidation;
using Mediator.Net.Context;
using Microsoft.EntityFrameworkCore;
using SJ.Node.Cli.Api.Infrastructure.MD5Tools;
using SJ.Node.Cli.Api.Primary.Bases;
using SJ.Node.Cli.Api.Primary.Contracts;
using SJ.Node.Cli.Api.Primary.Contracts.Bases;
using SJ.Node.Cli.Api.Primary.Entities;
using SJ.Node.Cli.Api.Realization.Bases;

namespace SJ.Node.Cli.Api.Realization.Handlers.UserHandlers;

public class RegisterUserHandler : IRegisterUserContract
{
    private readonly DbSet<User> userSet;
    private readonly ICurrent<User> currentUser;

    public RegisterUserHandler(DbSet<User> userSet, ICurrent<User> currentUser)
    {
        this.userSet = userSet;
        this.currentUser = currentUser;
    }

    public async Task Handle(IReceiveContext<RegisterUserCommand> context, CancellationToken cancellationToken)
    {
        var currentId = await currentUser.GetCurrentUserIdAsync();
        var current = await userSet.FirstOrDefaultAsync(e => e.Id == currentId, cancellationToken);
        if (current == null || !"matt.h".Equals(current.Username, StringComparison.OrdinalIgnoreCase))
        {
            throw new BusinessException("不开放注册", BusinessExceptionTypeEnum.Forbidden);
        }

        var existedUser =
            await userSet.FirstOrDefaultAsync(e => e.Username == context.Message.Username, cancellationToken);

        if (existedUser != null)
        {
            throw new BusinessException("用户已存在", BusinessExceptionTypeEnum.DataStatus);
        }

        var password = MD5EncryptionUtil.GetMD5Hash(context.Message.Password);
        await userSet.AddAsync(new User
        {
            Username = context.Message.Username,
            Password = password,
            Enable = true,
            CreatedBy = currentId
        }, cancellationToken);
    }

    public void Validate(ContractValidator<RegisterUserCommand> validator)
    {
        validator.RuleFor(e => e.Username)
            .NotEmpty();

        validator.RuleFor(e => e.Password)
            .NotEmpty();
    }

    public void Test(TestContext<RegisterUserCommand> context)
    {
        throw new NotImplementedException();
    }
}