namespace Visanion.Modules.Users.Application.Accounts.SendVerificationEmail;

using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.Abstractions.Identity;

public sealed record SendVerificationEmailCommand(string Email) : ICommand;

internal sealed class SendVerificationEmailCommandHandler(IIdentityProviderClient identityProvider)
    : ICommandHandler<SendVerificationEmailCommand>
{
    public async Task<Result> Handle(SendVerificationEmailCommand request, CancellationToken cancellationToken)
    {
        await identityProvider.ResendVerificationEmailAsync(AccountEmails.Normalize(request.Email), cancellationToken);

        return Result.Success();
    }
}
