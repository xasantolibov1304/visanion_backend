namespace Visanion.Modules.Billing.Application.Packages;

using FluentValidation;
using Visanion.Common.Application.Localization;
using Visanion.Common.Application.Validation;

internal static class PackageTermsValidator
{
    internal static void ValidateTerms<T>(this AbstractValidator<T> validator)
        where T : IPackageTerms
    {
        validator.RuleFor(x => x.PriceAmount).InclusiveBetween(0, PackageLimits.MaxPriceAmount);
        validator.RuleFor(x => x.Currency).NotEmpty().CurrencyCode();
        validator.RuleFor(x => x.ValidityDays).InclusiveBetween(1, PackageLimits.MaxValidityDays);
        validator.RuleFor(x => x.SortOrder).GreaterThanOrEqualTo(0);
        validator.RuleFor(x => x.Names).Translations(PackageLimits.NameMaxLength);
        validator.RuleFor(x => x.InterviewCredits).InclusiveBetween(1, PackageLimits.MaxInterviewCredits);
        validator.RuleFor(x => x.DailyInterviewLimit).InclusiveBetween(1, PackageLimits.MaxDailyInterviewLimit);
        validator.RuleFor(x => x.FeedbackDiscussionsPerInterview)
            .InclusiveBetween(0, PackageLimits.MaxFeedbackDiscussionsPerInterview);
        validator.RuleFor(x => x.FeedbackDiscussionMinutes)
            .InclusiveBetween(0, PackageLimits.MaxFeedbackDiscussionMinutes);
        validator.RuleFor(x => x.FeedbackDiscussionMinutes)
            .GreaterThan(0)
            .When(x => x.FeedbackDiscussionsPerInterview > 0);
    }
}
