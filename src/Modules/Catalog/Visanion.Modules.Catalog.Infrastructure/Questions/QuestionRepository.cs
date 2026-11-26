namespace Visanion.Modules.Catalog.Infrastructure.Questions;

using Microsoft.EntityFrameworkCore;
using Visanion.Modules.Catalog.Domain.Questions;
using Visanion.Modules.Catalog.Infrastructure.Database;

internal sealed class QuestionRepository(CatalogDbContext dbContext) : IQuestionRepository
{
    public async Task<Question?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.Questions
            .Include(x => x.Texts)
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    public void Insert(Question question) => dbContext.Questions.Add(question);
}
