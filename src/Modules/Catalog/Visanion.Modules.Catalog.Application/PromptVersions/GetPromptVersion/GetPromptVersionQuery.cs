namespace Visanion.Modules.Catalog.Application.PromptVersions.GetPromptVersion;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Domain.PromptVersions;

public sealed record GetPromptVersionQuery(Guid Id) : IQuery<PromptVersionDetailsResponse>;

internal sealed class GetPromptVersionQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetPromptVersionQuery, PromptVersionDetailsResponse>
{
    private const string Sql =
        $"""
        SELECT
            p.id AS {nameof(PromptVersionDetailsResponse.Id)},
            p.purpose AS {nameof(PromptVersionDetailsResponse.Purpose)},
            p.visa_type_id AS {nameof(PromptVersionDetailsResponse.VisaTypeId)},
            p.version AS {nameof(PromptVersionDetailsResponse.Version)},
            p.status AS {nameof(PromptVersionDetailsResponse.Status)},
            p.text AS {nameof(PromptVersionDetailsResponse.Text)},
            p.description AS {nameof(PromptVersionDetailsResponse.Description)},
            p.created_on_utc AS {nameof(PromptVersionDetailsResponse.CreatedOnUtc)},
            p.updated_on_utc AS {nameof(PromptVersionDetailsResponse.UpdatedOnUtc)},
            p.activated_on_utc AS {nameof(PromptVersionDetailsResponse.ActivatedOnUtc)},
            p.retired_on_utc AS {nameof(PromptVersionDetailsResponse.RetiredOnUtc)}
        FROM catalog.prompt_versions p
        WHERE p.id = @Id
        """;

    public async Task<Result<PromptVersionDetailsResponse>> Handle(
        GetPromptVersionQuery request,
        CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var promptVersion = await connection.QuerySingleOrDefaultAsync<PromptVersionDetailsResponse>(
            new CommandDefinition(Sql, new { request.Id }, cancellationToken: cancellationToken));

        return promptVersion is null
            ? Result.Failure<PromptVersionDetailsResponse>(PromptVersionErrors.NotFound)
            : promptVersion;
    }
}
