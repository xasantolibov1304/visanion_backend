namespace Visanion.Modules.Interviews.Application.Abstractions.Documents;

public interface IDocumentsService
{
    Task<IReadOnlyList<ApplicantDocument>> GetApplicantDocumentsAsync(
        Guid userId,
        string countryCode,
        string visaTypeCode,
        CancellationToken cancellationToken = default);
}

public sealed record ApplicantDocument(string Kind, IReadOnlyList<ApplicantDocumentFact> Facts);

public sealed record ApplicantDocumentFact(string Name, string Value);
