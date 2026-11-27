namespace Visanion.Modules.Documents.Application.Documents;

using Visanion.Modules.Documents.Application.Documents.GetMyDocuments;

internal static class DocumentColumns
{
    internal const string Sql =
        $"""
            d.id AS {nameof(DocumentSummaryResponse.Id)},
            d.country_code AS {nameof(DocumentSummaryResponse.CountryCode)},
            d.visa_type_code AS {nameof(DocumentSummaryResponse.VisaTypeCode)},
            d.kind AS {nameof(DocumentSummaryResponse.Kind)},
            d.file_name AS {nameof(DocumentSummaryResponse.FileName)},
            d.content_type AS {nameof(DocumentSummaryResponse.ContentType)},
            d.size_bytes AS {nameof(DocumentSummaryResponse.SizeBytes)},
            d.status AS {nameof(DocumentSummaryResponse.Status)},
            d.kind_matches AS {nameof(DocumentSummaryResponse.KindMatches)},
            d.failure_code AS {nameof(DocumentSummaryResponse.FailureCode)},
            d.file_deleted_on_utc IS NULL AS {nameof(DocumentSummaryResponse.HasFile)},
            d.uploaded_on_utc AS {nameof(DocumentSummaryResponse.UploadedOnUtc)},
            d.analyzed_on_utc AS {nameof(DocumentSummaryResponse.AnalyzedOnUtc)},
            d.file_expires_on_utc AS {nameof(DocumentSummaryResponse.FileExpiresOnUtc)}
        """;
}
