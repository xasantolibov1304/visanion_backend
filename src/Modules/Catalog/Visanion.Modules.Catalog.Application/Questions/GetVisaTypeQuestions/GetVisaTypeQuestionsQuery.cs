namespace Visanion.Modules.Catalog.Application.Questions.GetVisaTypeQuestions;

using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Application.VisaTypes;
using Visanion.Modules.Catalog.Domain.VisaTypes;

public sealed record GetVisaTypeQuestionsQuery(string CountryCode, string VisaTypeCode, string Locale)
    : IQuery<IReadOnlyList<VisaTypeQuestionResponse>>;

internal sealed class GetVisaTypeQuestionsQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetVisaTypeQuestionsQuery, IReadOnlyList<VisaTypeQuestionResponse>>
{
    public async Task<Result<IReadOnlyList<VisaTypeQuestionResponse>>> Handle(
        GetVisaTypeQuestionsQuery request,
        CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var visaTypeId = await ActiveVisaTypeLookup.FindIdAsync(
            connection,
            request.CountryCode,
            request.VisaTypeCode,
            cancellationToken);

        if (visaTypeId is null)
        {
            return Result.Failure<IReadOnlyList<VisaTypeQuestionResponse>>(VisaTypeErrors.NotFound);
        }

        return Result.Success(
            await VisaTypeQuestionReader.ReadActiveAsync(connection, visaTypeId.Value, request.Locale, cancellationToken));
    }
}
