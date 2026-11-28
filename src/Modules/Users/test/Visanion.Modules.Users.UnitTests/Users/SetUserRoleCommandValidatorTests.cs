namespace Visanion.Modules.Users.UnitTests.Users;

using Visanion.Modules.Users.Application.Users.SetUserRole;

public class SetUserRoleCommandValidatorTests
{
    [Theory]
    [InlineData("user")]
    [InlineData("admin")]
    public void Validate_AcceptsAKnownRole(string role)
    {
        Assert.True(new SetUserRoleCommandValidator().Validate(new SetUserRoleCommand(Guid.NewGuid(), role)).IsValid);
    }

    [Theory]
    [InlineData("")]
    [InlineData("Admin")]
    [InlineData("superadmin")]
    public void Validate_RejectsAnUnknownRole(string role)
    {
        Assert.False(new SetUserRoleCommandValidator().Validate(new SetUserRoleCommand(Guid.NewGuid(), role)).IsValid);
    }
}
