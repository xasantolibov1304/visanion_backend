namespace Visanion.Modules.Catalog.Application.VisaTypes;

public static class VisaTypeLimits
{
    public const int CodeMaxLength = 16;
    public const int NameMaxLength = 200;
    public const string CodePattern = "^[A-Z0-9]+([/-][A-Z0-9]+)*$";
}
