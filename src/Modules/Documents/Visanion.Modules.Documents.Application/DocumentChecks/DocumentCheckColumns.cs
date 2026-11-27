namespace Visanion.Modules.Documents.Application.DocumentChecks;

using Visanion.Modules.Documents.Application.DocumentChecks.GetMyDocumentChecks;

internal static class DocumentCheckColumns
{
    internal const string Sql =
        $"""
            c.id AS {nameof(DocumentCheckSummaryResponse.Id)},
            c.country_code AS {nameof(DocumentCheckSummaryResponse.CountryCode)},
            c.visa_type_code AS {nameof(DocumentCheckSummaryResponse.VisaTypeCode)},
            c.language AS {nameof(DocumentCheckSummaryResponse.Language)},
            c.status AS {nameof(DocumentCheckSummaryResponse.Status)},
            c.risk_level AS {nameof(DocumentCheckSummaryResponse.RiskLevel)},
            c.failure_code AS {nameof(DocumentCheckSummaryResponse.FailureCode)},
            cardinality(c.document_ids) AS {nameof(DocumentCheckSummaryResponse.DocumentCount)},
            c.requested_on_utc AS {nameof(DocumentCheckSummaryResponse.RequestedOnUtc)},
            c.completed_on_utc AS {nameof(DocumentCheckSummaryResponse.CompletedOnUtc)}
        """;
}
