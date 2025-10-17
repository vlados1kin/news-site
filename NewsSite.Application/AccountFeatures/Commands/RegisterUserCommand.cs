using MediatR;
using Microsoft.AspNetCore.Identity;

namespace NewsSite.Application.AccountFeatures.Commands;

public sealed record RegisterUserCommand(string Email, string Password) : IRequest<IdentityResult>;

public sealed class RegisterUserCommandHandler(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager) : IRequestHandler<RegisterUserCommand, IdentityResult>
{
    public async Task<IdentityResult> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var user = new IdentityUser { UserName = request.Email, Email = request.Email };
        
        var result = await userManager.CreateAsync(user, request.Password);

        if (result.Succeeded)
        {
            await signInManager.SignInAsync(user, isPersistent: false);
        }

        return result;
    }
}