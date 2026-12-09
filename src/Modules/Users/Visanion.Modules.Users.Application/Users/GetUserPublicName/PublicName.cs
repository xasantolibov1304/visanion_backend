namespace Visanion.Modules.Users.Application.Users.GetUserPublicName;

internal static class PublicName
{
    public static string Format(string firstName, string lastName)
    {
        var first = firstName.Trim();
        var last = lastName.Trim();

        return last.Length == 0 ? first : $"{first} {char.ToUpperInvariant(last[0])}.";
    }
}
