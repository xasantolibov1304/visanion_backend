namespace Visanion.Modules.Documents.Application.Documents.GetMyDocumentFile;

using Dapper;
using Microsoft.Extensions.Options;
using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Files;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Documents.Application.Abstractions.Authentication;
using Visanion.Modules.Documents.Domain.Documents;

public sealed record GetMyDocumentFileQuery(Guid DocumentId) : IQuery<DocumentFileResponse>;

internal sealed class GetMyDocumentFileQueryHandler(
    IDbConnectionFactory dbConnectionFactory,
    ICurrentUser currentUser,
    IFileStorage fileStorage,
    IDateTimeProvider dateTimeProvider,
    IOptions<DocumentOptions> options) : IQueryHandler<GetMyDocumentFileQuery, DocumentFileResponse>
{
    private const string Sql =
        $"""
        SELECT
            d.storage_key AS {nameof(FileRow.StorageKey)},
            d.file_deleted_on_utc IS NULL AS {nameof(FileRow.HasFile)}
        FROM documents.documents d
        WHERE d.id = @DocumentId
          AND d.user_id = @UserId
        """;

    public async Task<Result<DocumentFileResponse>> Handle(GetMyDocumentFileQuery request, CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var file = await connection.QuerySingleOrDefaultAsync<FileRow>(
            new CommandDefinition(Sql, new { request.DocumentId, currentUser.UserId }, cancellationToken: cancellationToken));

        if (file is null)
        {
            return Result.Failure<DocumentFileResponse>(DocumentErrors.NotFound);
        }

        if (!file.HasFile)
        {
            return Result.Failure<DocumentFileResponse>(DocumentErrors.FileDeleted);
        }

        var lifetime = TimeSpan.FromMinutes(options.Value.DownloadUrlMinutes);
        var url = await fileStorage.GetDownloadUrlAsync(file.StorageKey, lifetime, cancellationToken);

        return new DocumentFileResponse(url, dateTimeProvider.UtcNow.Add(lifetime));
    }

    private sealed class FileRow
    {
        public string StorageKey { get; init; } = string.Empty;
        public bool HasFile { get; init; }
    }
}
