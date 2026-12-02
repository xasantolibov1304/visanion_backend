namespace Visanion.Modules.Catalog.Application.DocumentTypes;

using Visanion.Modules.Catalog.Domain.DocumentTypes;

public interface IDocumentTypeInput
{
    DocumentCategory Category { get; }

    int SortOrder { get; }

    bool AllowsMultipleFiles { get; }

    IReadOnlyDictionary<string, string> Names { get; }
}
