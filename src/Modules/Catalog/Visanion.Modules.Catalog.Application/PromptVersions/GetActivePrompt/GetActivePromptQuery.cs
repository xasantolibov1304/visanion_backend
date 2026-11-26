namespace Visanion.Modules.Catalog.Application.PromptVersions.GetActivePrompt;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Application.VisaTypes;
using Visanion.Modules.Catalog.Domain.PromptVersions;
using Visanion.Modules.Catalog.Domain.VisaTypes;

public sealed record GetActivePromptQuery(PromptPurpose Purpose, string CountryCode, string VisaTypeCode)
    : IQuery<ActivePromptResponse>;

internal sealed class GetActivePromptQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetActivePromptQuery, ActivePromptResponse>
{
    private const string Sql =
        $"""
        SELECT
            p.id AS {nameof(ActivePromptResponse.Id)},
            p.version AS {nameof(ActivePromptResponse.Version)},
            p.text AS {nameof(ActivePromptResponse.Text)}
        FROM catalog.prompt_versions p
        WHERE p.purpose = @Purpose
          AND p.visa_type_id = @VisaTypeId
          AND p.status = @Active
        ORDER BY p.activated_on_utc DESC
        LIMIT 1
        """;

    public async Task<Result<ActivePromptResponse>> Handle(GetActivePromptQuery request, CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var visaTypeId = await ActiveVisaTypeLookup.FindIdAsync(
            connection,
            request.CountryCode,
            request.VisaTypeCode,
            cancellationToken);

        if (visaTypeId is null)
        {
            return Result.Failure<ActivePromptResponse>(VisaTypeErrors.NotFound);
        }

        var prompt = await connection.QuerySingleOrDefaultAsync<ActivePromptResponse>(
            new CommandDefinition(
                Sql,
                new
                {
                    Purpose = (int)request.Purpose,
                    VisaTypeId = visaTypeId,
                    Active = (int)PromptVersionStatus.Active
                },
                cancellationToken: cancellationToken));

        return prompt is null
            ? Result.Failure<ActivePromptResponse>(PromptVersionErrors.ActiveNotFound)
            : prompt;
    }
}
