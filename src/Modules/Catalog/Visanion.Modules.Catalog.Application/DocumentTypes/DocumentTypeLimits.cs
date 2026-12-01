namespace Visanion.Modules.Catalog.Application.DocumentTypes;

public static class DocumentTypeLimits
{
    public const int CodeMaxLength = 64;
    public const int NameMaxLength = 200;
    public const int MaxSortOrder = 10_000;
    public const string CodePattern = "^[a-z0-9]+(-[a-z0-9]+)*$";
}
