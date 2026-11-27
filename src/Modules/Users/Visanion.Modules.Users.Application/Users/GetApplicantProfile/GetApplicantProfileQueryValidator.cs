namespace Visanion.Modules.Users.Application.Users.GetApplicantProfile;

using FluentValidation;

internal sealed class GetApplicantProfileQueryValidator : AbstractValidator<GetApplicantProfileQuery>
{
    public GetApplicantProfileQueryValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
    }
}
