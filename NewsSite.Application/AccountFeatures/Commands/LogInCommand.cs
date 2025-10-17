using MediatR;
using Microsoft.AspNetCore.Identity;
using NewsSite.Domain.Exceptions;

namespace NewsSite.Application.AccountFeatures.Commands;

public sealed record LogInCommand(string Email, string Password, bool RememberMe) : IRequest<SignInResult>;

public sealed class LogInCommandHandler(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager) : IRequestHandler<LogInCommand, SignInResult>
{
    public async Task<SignInResult> Handle(LogInCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email);

        if (user == null)
        {
            return SignInResult.Failed;
        }

        return await signInManager.PasswordSignInAsync(user, request.Password, request.RememberMe, false);
    }
}