namespace SJ.Node.Cli.Api.Infrastructure.Bases;

public interface IJsonFileSetting : ISetting
{
    string JsonFilePath { get; }
}