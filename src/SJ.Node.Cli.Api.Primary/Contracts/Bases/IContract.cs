using Mediator.Net.Contracts;

namespace SJ.Node.Cli.Api.Primary.Contracts.Bases;

public interface IContract<T> where T : IMessage
{
    void Validate(ContractValidator<T> validator);
}