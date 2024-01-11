using Mediator.Net.Contracts;
using SJ.Node.Cli.Api.Primary.Contracts.Bases;
using SJ.Node.Cli.Api.Primary.Entities;

namespace SJ.Node.Cli.Api.Primary.Contracts;

public interface ICreateScriptContract : ICommandContract<CreateScriptCommand>
{
    
}

public class CreateScriptCommand : ICommand
{
    public string Name { get; set; }
    public string Content { get; set; }
    public string? Platform { get; set; }
    public string? Label { get; set; }
    public ScriptLanguageEnum Language { get; set; }
}