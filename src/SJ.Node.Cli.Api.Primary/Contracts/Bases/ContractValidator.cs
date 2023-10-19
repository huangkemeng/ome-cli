using FluentValidation;
using Mediator.Net.Contracts;

namespace SJ.Node.Cli.Api.Primary.Contracts.Bases;

public class ContractValidator<TMessage> : AbstractValidator<TMessage> where TMessage : IMessage
{
}