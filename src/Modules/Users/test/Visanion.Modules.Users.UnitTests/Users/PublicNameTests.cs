namespace Visanion.Modules.Users.UnitTests.Users;

using Visanion.Modules.Users.Application.Users.GetUserPublicName;

public class PublicNameTests
{
    [Theory]
    [InlineData("Aziza", "Karimova", "Aziza K.")]
    [InlineData(" Aziza ", " karimova", "Aziza K.")]
    [InlineData("Aziza", "", "Aziza")]
    [InlineData("Aziza", "  ", "Aziza")]
    public void Format_ShowsTheFirstNameAndTheLastInitial(string firstName, string lastName, string expected) =>
        Assert.Equal(expected, PublicName.Format(firstName, lastName));
}
