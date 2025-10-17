using MediatR;
using Microsoft.AspNetCore.Identity;

namespace NewsSite.Application.AccountFeatures.Commands;

public sealed record LogOutCommand : IRequest<bool>;

public sealed class LogOutCommandHandler(SignInManager<IdentityUser> signInManager) : IRequestHandler<LogOutCommand, bool>
{
    public async Task<bool> Handle(LogOutCommand request, CancellationToken cancellationToken)
    {
        await signInManager.SignOutAsync();

        return true;
    }
}