namespace Visanion.Modules.Users.Application.Users.SetUserRole;

using FluentValidation;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Application.Validation;
using Visanion.Modules.Users.Domain.Users;

internal sealed class SetUserRoleCommandValidator : AbstractValidator<SetUserRoleCommand>
{
    public SetUserRoleCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.Role).Must(role => Roles.All.Contains(role)).WithError(UserErrors.RoleUnknown);
    }
}
