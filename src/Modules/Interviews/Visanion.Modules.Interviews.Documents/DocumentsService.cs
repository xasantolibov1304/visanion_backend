namespace Visanion.Modules.Interviews.Documents;

using MediatR;
using Visanion.Modules.Documents.Application.Documents.GetDocumentFacts;
using Visanion.Modules.Interviews.Application.Abstractions.Documents;

public sealed class DocumentsService(ISender sender) : IDocumentsService
{
    public async Task<IReadOnlyList<ApplicantDocument>> GetApplicantDocumentsAsync(
        Guid userId,
        string countryCode,
        string visaTypeCode,
        CancellationToken cancellationToken = default)
    {
        var documents = await sender.Send(new GetDocumentFactsQuery(userId, countryCode, visaTypeCode), cancellationToken);

        return documents.IsSuccess
            ? [.. documents.Data.Select(ToApplicantDocument)]
            : [];
    }

    private static ApplicantDocument ToApplicantDocument(DocumentFactsResponse document) =>
        new(
            document.Kind.ToString(),
            [.. document.Facts.Select(fact => new ApplicantDocumentFact(fact.Field.ToString(), fact.Value))]);
}
