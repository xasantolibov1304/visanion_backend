namespace Visanion.Modules.Catalog.Infrastructure.OnboardingQuestions;

using Microsoft.EntityFrameworkCore;
using Visanion.Modules.Catalog.Domain.OnboardingQuestions;
using Visanion.Modules.Catalog.Infrastructure.Database;

internal sealed class OnboardingQuestionRepository(CatalogDbContext dbContext) : IOnboardingQuestionRepository
{
    public async Task<OnboardingQuestion?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.OnboardingQuestions
            .Include(x => x.Texts)
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<bool> IsKeyTakenAsync(Guid visaTypeId, string key, CancellationToken cancellationToken = default) =>
        await dbContext.OnboardingQuestions.AnyAsync(x => x.VisaTypeId == visaTypeId && x.Key == key, cancellationToken);

    public void Insert(OnboardingQuestion question) => dbContext.OnboardingQuestions.Add(question);
}
