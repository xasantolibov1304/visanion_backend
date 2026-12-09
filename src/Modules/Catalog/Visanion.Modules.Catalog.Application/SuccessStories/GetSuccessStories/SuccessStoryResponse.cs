namespace Visanion.Modules.Catalog.Application.SuccessStories.GetSuccessStories;

public sealed record SuccessStoryResponse(
    Guid Id,
    string CountryCode,
    string VisaTypeCode,
    string VisaTypeName,
    string City,
    string Title,
    string Body)
{
    public Uri? ImageUrl { get; init; }
}
