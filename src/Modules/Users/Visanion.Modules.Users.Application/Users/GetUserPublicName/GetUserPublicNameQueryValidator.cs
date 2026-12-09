namespace Visanion.Modules.Users.Application.Users.GetUserPublicName;

using FluentValidation;

internal sealed class GetUserPublicNameQueryValidator : AbstractValidator<GetUserPublicNameQuery>
{
    public GetUserPublicNameQueryValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
    }
}
