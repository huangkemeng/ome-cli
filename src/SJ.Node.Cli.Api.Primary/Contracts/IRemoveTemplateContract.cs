using Mediator.Net.Contracts;
using SJ.Node.Cli.Api.Primary.Contracts.Bases;

namespace SJ.Node.Cli.Api.Primary.Contracts;

public interface IRemoveTemplateContract : ICommandContract<RemoveTemplateCommand>
{
}

public class RemoveTemplateCommand : ICommand
{
    public Guid TemplateId { get; set; }
}