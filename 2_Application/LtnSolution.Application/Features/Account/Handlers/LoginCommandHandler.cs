using LtnSolution.Application.Features.Account.Commands;
using LtnSolution.Application.Interfaces;
using LtnSolution.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace LtnSolution.Application.Features.Account.Handlers
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, string>
{
    private readonly UserManager<AppUser> _userManager;
    private readonly ITokenService _tokenService;

    public LoginCommandHandler(UserManager<AppUser> userManager, ITokenService tokenService)
    {
        _userManager = userManager;
        _tokenService = tokenService;
    }

    public async Task<string> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByNameAsync(request.Username);
        if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password))
            throw new UnauthorizedAccessException("Tên người dùng hoặc mật khẩu không chính xác.");

        return _tokenService.CreateToken(user);
    }
}
}
