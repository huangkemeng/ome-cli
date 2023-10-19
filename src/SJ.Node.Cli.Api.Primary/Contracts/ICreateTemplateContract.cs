using Mediator.Net.Contracts;
using SJ.Node.Cli.Api.Primary.Contracts.Bases;

namespace SJ.Node.Cli.Api.Primary.Contracts;

public interface ICreateTemplateContract : ICommandContract<CreateTemplateCommand>
{
}

public class CreateTemplateCommand : ICommand
{
    public string Name { get; set; }
    public string GitUrl { get; set; }
    public string? Replaced { get; set; }
    public string? SetupScriptFileName { get; set; }
    public string? Label { get; set; }
}