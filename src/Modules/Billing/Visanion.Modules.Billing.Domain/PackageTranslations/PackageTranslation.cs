namespace Visanion.Modules.Billing.Domain.PackageTranslations;

public sealed class PackageTranslation
{
    public Guid Id { get; set; }
    public Guid PackageId { get; set; }
    public string Locale { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    public static PackageTranslation Create(Guid packageId, string locale, string name) =>
        new()
        {
            Id = Guid.NewGuid(),
            PackageId = packageId,
            Locale = locale,
            Name = name
        };

    public void Rename(string name) => Name = name;
}
