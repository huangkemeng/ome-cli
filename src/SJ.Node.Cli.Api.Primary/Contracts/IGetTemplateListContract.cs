using Mediator.Net.Contracts;
using SJ.Node.Cli.Api.Primary.Contracts.Bases;

namespace SJ.Node.Cli.Api.Primary.Contracts;

public interface IGetTemplateListContract : IRequestContract<GetTemplateListRequest, GetTemplateListResponse>
{
}

public class GetTemplateListRequest : IRequest
{
    public bool OnlyMine { get; set; }
}

public class GetTemplateListResponse : IResponse
{
    public List<GetTemplateListInnerTemplateDto> List { get; set; }
}

public class GetTemplateListInnerTemplateDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string GitUrl { get; set; }
    public string? Replaced { get; set; }
    public string? SetupScriptFileName { get; set; }
    public string? Label { get; set; }
    public bool IsPublic { get; set; }
    
    public bool IsMine { get; set; }
}