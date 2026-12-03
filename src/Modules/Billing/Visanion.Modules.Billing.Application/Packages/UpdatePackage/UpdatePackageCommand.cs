namespace Visanion.Modules.Billing.Application.Packages.UpdatePackage;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Localization;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Billing.Application.Abstractions.Data;
using Visanion.Modules.Billing.Domain.Packages;

public sealed record UpdatePackageCommand : ICommand, IPackageTerms
{
    public Guid Id { get; init; }
    public long PriceAmount { get; init; }
    public string Currency { get; init; } = string.Empty;
    public int? InterviewCredits { get; init; }
    public int? DailyInterviewLimit { get; init; }
    public int FeedbackDiscussionsPerInterview { get; init; }
    public int FeedbackDiscussionMinutes { get; init; }
    public int ValidityDays { get; init; }
    public int SortOrder { get; init; }
    public bool IsActive { get; init; }
    public IReadOnlyDictionary<string, string> Names { get; init; } = new Dictionary<string, string>();
}

internal sealed class UpdatePackageCommandHandler(
    IUnitOfWork unitOfWork,
    IPackageRepository repository,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<UpdatePackageCommand>
{
    public async Task<Result> Handle(UpdatePackageCommand request, CancellationToken cancellationToken)
    {
        var package = await repository.GetAsync(request.Id, cancellationToken);
        if (package is null)
        {
            return Result.Failure(PackageErrors.NotFound);
        }

        if (!IsTermsComplete(package.Kind, request))
        {
            return Result.Failure(package.Kind == PackageKind.Credits
                ? PackageErrors.CreditsRequired
                : PackageErrors.DailyLimitRequired);
        }

        var utcNow = dateTimeProvider.UtcNow;

        package.Change(
            request.PriceAmount,
            request.Currency,
            request.InterviewCredits,
            request.DailyInterviewLimit,
            request.FeedbackDiscussionsPerInterview,
            request.FeedbackDiscussionMinutes,
            request.ValidityDays,
            request.SortOrder,
            utcNow);
        package.Rename(request.Names.Trimmed(), utcNow);

        if (request.IsActive)
        {
            package.Activate(utcNow);
        }
        else
        {
            package.Deactivate(utcNow);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    private static bool IsTermsComplete(PackageKind kind, UpdatePackageCommand request) =>
        kind == PackageKind.Credits ? request.InterviewCredits is > 0 : request.DailyInterviewLimit is > 0;
}
