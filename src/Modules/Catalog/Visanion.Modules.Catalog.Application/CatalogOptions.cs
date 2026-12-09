namespace Visanion.Modules.Catalog.Application;

public sealed class CatalogOptions
{
    public const string SectionName = "Catalog";

    public int SuccessStoryImageUrlMinutes { get; init; } = 60;
}
