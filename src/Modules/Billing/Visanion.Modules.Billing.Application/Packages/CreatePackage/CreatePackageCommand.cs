namespace Visanion.Modules.Billing.Application.Packages.CreatePackage;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Localization;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Billing.Application.Abstractions.Data;
using Visanion.Modules.Billing.Domain.Packages;

public sealed record CreatePackageCommand : ICommand<Guid>, IPackageTerms
{
    public string Code { get; init; } = string.Empty;
    public PackageKind Kind { get; init; }
    public long PriceAmount { get; init; }
    public string Currency { get; init; } = string.Empty;
    public int? InterviewCredits { get; init; }
    public int? DailyInterviewLimit { get; init; }
    public int FeedbackDiscussionsPerInterview { get; init; }
    public int FeedbackDiscussionMinutes { get; init; }
    public int ValidityDays { get; init; }
    public int SortOrder { get; init; }
    public IReadOnlyDictionary<string, string> Names { get; init; } = new Dictionary<string, string>();
}

internal sealed class CreatePackageCommandHandler(
    IUnitOfWork unitOfWork,
    IPackageRepository repository,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<CreatePackageCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreatePackageCommand request, CancellationToken cancellationToken)
    {
        if (await repository.IsCodeTakenAsync(request.Code, cancellationToken))
        {
            return Result.Failure<Guid>(PackageErrors.CodeTaken);
        }

        var package = Package.Create(
            request.Code,
            request.Kind,
            request.PriceAmount,
            request.Currency,
            request.InterviewCredits,
            request.DailyInterviewLimit,
            request.FeedbackDiscussionsPerInterview,
            request.FeedbackDiscussionMinutes,
            request.ValidityDays,
            request.SortOrder,
            request.Names.Trimmed(),
            dateTimeProvider.UtcNow);

        repository.Insert(package);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return package.Id;
    }
}
