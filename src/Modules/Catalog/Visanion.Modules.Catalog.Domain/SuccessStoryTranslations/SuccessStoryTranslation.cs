namespace Visanion.Modules.Catalog.Domain.SuccessStoryTranslations;

public sealed class SuccessStoryTranslation
{
    public Guid Id { get; set; }
    public Guid SuccessStoryId { get; set; }
    public string Locale { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;

    public static SuccessStoryTranslation Create(Guid successStoryId, string locale, string city, string title, string body) =>
        new()
        {
            Id = Guid.NewGuid(),
            SuccessStoryId = successStoryId,
            Locale = locale,
            City = city,
            Title = title,
            Body = body
        };

    public void Rewrite(string city, string title, string body)
    {
        City = city;
        Title = title;
        Body = body;
    }
}
