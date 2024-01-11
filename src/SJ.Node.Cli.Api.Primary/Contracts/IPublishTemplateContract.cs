using Mediator.Net.Contracts;
using SJ.Node.Cli.Api.Primary.Contracts.Bases;

namespace SJ.Node.Cli.Api.Primary.Contracts;

public interface IPublishTemplateContract : ICommandContract<PublishTemplateCommand>
{
    
}
public class PublishTemplateCommand : ICommand
{
    public Guid TemplateId { get; set; }
    public bool IsPublish { get; set; }
}