using FluentValidation;
using Mediator.Net.Contracts;

namespace SJ.Node.Cli.Api.Primary.Contracts.Bases;

public class ContractValidationContext : ValidationContext<IMessage>
{
    public ContractValidationContext(IMessage message) : base(message)
    {
    }
}