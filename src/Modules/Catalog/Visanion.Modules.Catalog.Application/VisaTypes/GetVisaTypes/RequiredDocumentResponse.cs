namespace Visanion.Modules.Catalog.Application.VisaTypes.GetVisaTypes;

using Visanion.Modules.Catalog.Domain.DocumentTypes;

public sealed record RequiredDocumentResponse(string Code, string Name, DocumentCategory Category, bool AllowsMultipleFiles);
