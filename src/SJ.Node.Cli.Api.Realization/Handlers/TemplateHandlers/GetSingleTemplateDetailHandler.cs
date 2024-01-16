using FluentValidation;
using Mediator.Net.Context;
using Microsoft.EntityFrameworkCore;
using SJ.Node.Cli.Api.Primary.Bases;
using SJ.Node.Cli.Api.Primary.Contracts;
using SJ.Node.Cli.Api.Primary.Contracts.Bases;
using SJ.Node.Cli.Api.Primary.Entities;
using SJ.Node.Cli.Api.Realization.Bases;

namespace SJ.Node.Cli.Api.Realization.Handlers.TemplateHandlers;

public class GetSingleTemplateDetailHandler : IGetSingleTemplateDetailContract
{
    private readonly DbSet<Template> templateSet;
    private readonly ICurrent<User> currentUser;

    public GetSingleTemplateDetailHandler(DbSet<Template> templateSet, ICurrent<User> currentUser)
    {
        this.templateSet = templateSet;
        this.currentUser = currentUser;
    }

    public async Task<GetSingleTemplateDetailResponse> Handle(IReceiveContext<GetSingleTemplateDetailRequest> context,
        CancellationToken cancellationToken)
    {
        var userId = await currentUser.GetCurrentUserIdAsync();
        var template = await templateSet.FirstOrDefaultAsync(
            e => e.CreatedBy == userId && e.Id == context.Message.TemplateId,
            cancellationToken);
        if (template is null)
        {
            throw new BusinessException($"模板‘{context.Message.TemplateId}’不存在", BusinessExceptionTypeEnum.DataNull);
        }

        return new GetSingleTemplateDetailResponse
        {
            Id = template.Id,
            IsPublic = template.IsPublic,
            GitUrl = template.GitUrl,
            Label = template.Label,
            Name = template.Name,
            Replaced = template.Replaced,
            SetupScriptFileName = template.SetupScriptFileName
        };
    }

    public void Validate(ContractValidator<GetSingleTemplateDetailRequest> validator)
    {
        validator.RuleFor(e => e.TemplateId)
            .NotEmpty();
    }

    public void Test(TestContext<GetSingleTemplateDetailRequest, GetSingleTemplateDetailResponse> context)
    {
        throw new NotImplementedException();
    }
}