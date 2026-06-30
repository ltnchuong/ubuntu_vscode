using MediatR;

namespace LtnSolution.Application.Features.Account.Commands
{
    public record LoginCommand(string Username, string Password) : IRequest<string>; // Trả về Token
}
