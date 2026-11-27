namespace Visanion.Modules.Documents.Application.Documents.GetDocumentFacts;

using Visanion.Modules.Documents.Domain.ExtractedFields;

public static class SharedDocumentFields
{
    public static readonly IReadOnlyCollection<DocumentField> All =
    [
        DocumentField.DocumentTitle,
        DocumentField.Nationality,
        DocumentField.IssueDate,
        DocumentField.ExpiryDate,
        DocumentField.IssuingCountry,
        DocumentField.InstitutionName,
        DocumentField.ProgramName,
        DocumentField.ProgramStartDate,
        DocumentField.ProgramEndDate,
        DocumentField.EmployerName,
        DocumentField.JobTitle,
        DocumentField.EmploymentStartDate,
        DocumentField.Income,
        DocumentField.Balance,
        DocumentField.Currency,
        DocumentField.PeriodStart,
        DocumentField.PeriodEnd,
        DocumentField.Sponsor
    ];
}
