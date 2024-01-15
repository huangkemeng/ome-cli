using Mediator.Net.Contracts;
using SJ.Node.Cli.Api.Primary.Contracts.Bases;

namespace SJ.Node.Cli.Api.Primary.Contracts;

public interface IUpdateTemplateContract : ICommandContract<UpdateTemplateCommand>
{
}

public class UpdateTemplateCommand : ICommand
{
    public Guid TemplateId { get; set; }
    public string Name { get; set; }
    public string GitUrl { get; set; }
    public string? Replaced { get; set; }
    public string? Label { get; set; }
}