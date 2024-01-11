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

public class ChangePasswordHandler : IChangePasswordContract
{
    private readonly ICurrent<User> currentUser;
    private readonly DbSet<User> userSet;

    public void Validate(ContractValidator<ChangePasswordCommand> validator)
    {
        validator.RuleFor(e => e.OldPassword)
            .NotEmpty();

        validator.RuleFor(e => e.NewPassword)
            .NotEmpty();
    }

    public void Test(TestContext<ChangePasswordCommand> context)
    {
    }

    public ChangePasswordHandler(ICurrent<User> currentUser, DbSet<User> userSet)
    {
        this.currentUser = currentUser;
        this.userSet = userSet;
    }

    public async Task Handle(IReceiveContext<ChangePasswordCommand> context, CancellationToken cancellationToken)
    {
        var currentId = await currentUser.GetCurrentUserIdAsync();
        var oldMd5 = MD5EncryptionUtil.GetMD5Hash(context.Message.OldPassword);
        var user = await userSet.FirstOrDefaultAsync(e => e.Id == currentId && e.Password == oldMd5, cancellationToken);
        if (user == null)
        {
            throw new BusinessException("用户不存在或旧密码不正确", BusinessExceptionTypeEnum.DataNull);
        }

        if (!user.Enable)
        {
            throw new BusinessException("当前用户已被禁用", BusinessExceptionTypeEnum.Forbidden);
        }

        var newMd5 = MD5EncryptionUtil.GetMD5Hash(context.Message.NewPassword);
        user.Password = newMd5;
    }
}