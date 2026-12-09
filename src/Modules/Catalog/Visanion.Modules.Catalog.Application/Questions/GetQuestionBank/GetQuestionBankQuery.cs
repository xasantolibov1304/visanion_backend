namespace Visanion.Modules.Catalog.Application.Questions.GetQuestionBank;

using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Application.VisaTypes;
using Visanion.Modules.Catalog.Domain.VisaTypes;

public sealed record GetQuestionBankQuery(Guid VisaTypeId, string Locale) : IQuery<IReadOnlyList<VisaTypeQuestionResponse>>;

internal sealed class GetQuestionBankQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetQuestionBankQuery, IReadOnlyList<VisaTypeQuestionResponse>>
{
    public async Task<Result<IReadOnlyList<VisaTypeQuestionResponse>>> Handle(
        GetQuestionBankQuery request,
        CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        if (!await ActiveVisaTypeLookup.IsActiveAsync(connection, request.VisaTypeId, cancellationToken))
        {
            return Result.Failure<IReadOnlyList<VisaTypeQuestionResponse>>(VisaTypeErrors.NotFound);
        }

        return Result.Success(
            await VisaTypeQuestionReader.ReadActiveAsync(connection, request.VisaTypeId, request.Locale, cancellationToken));
    }
}
