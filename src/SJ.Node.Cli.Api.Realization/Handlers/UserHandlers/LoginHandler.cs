using FluentValidation;
using Mediator.Net.Context;
using Microsoft.EntityFrameworkCore;
using SJ.Node.Cli.Api.Infrastructure.Jwt;
using SJ.Node.Cli.Api.Infrastructure.MD5Tools;
using SJ.Node.Cli.Api.Primary.Contracts;
using SJ.Node.Cli.Api.Primary.Contracts.Bases;
using SJ.Node.Cli.Api.Primary.Entities;
using SJ.Node.Cli.Api.Realization.Bases;

namespace SJ.Node.Cli.Api.Realization.Handlers.UserHandlers;

/// <summary>
/// 一个契约的实现的例子，可以删除
/// </summary>
public class LoginHandler : ILoginContract
{
    private readonly DbSet<User> useSet;
    private readonly JwtService jwtService;

    public LoginHandler(DbSet<User> useSet, JwtService jwtService)
    {
        this.useSet = useSet;
        this.jwtService = jwtService;
    }

    public void Validate(ContractValidator<LoginCommand> validator)
    {
        validator.RuleFor(e => e.Username)
            .NotEmpty();

        validator.RuleFor(e => e.Password)
            .NotEmpty();
    }

    public async Task<LoginResponse> Handle(IReceiveContext<LoginCommand> context, CancellationToken cancellationToken)
    {
        var password = MD5EncryptionUtil.GetMD5Hash(context.Message.Password);
        var user = await useSet.FirstOrDefaultAsync(e =>
            e.Username == context.Message.Username && e.Password == password, cancellationToken);
        if (user == null)
        {
            throw new BusinessException("用户名或密码错误", BusinessExceptionTypeEnum.UnauthorizedIdentity);
        }

        if (!user.Enable)
        {
            throw new BusinessException("当前用户已被禁用", BusinessExceptionTypeEnum.UnauthorizedIdentity);
        }

        var accessToken = jwtService.GenerateAccessJwtToken(user.Id.ToString());
        return new LoginResponse
        {
            AccessToken = accessToken
        };
    }

    public void Test(TestContext<LoginCommand, LoginResponse> context)
    {
        throw new NotImplementedException();
    }
}