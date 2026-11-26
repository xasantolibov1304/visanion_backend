namespace Visanion.Modules.Catalog.UnitTests;

using Visanion.Modules.Catalog.Application.Abstractions.Data;
using Visanion.Modules.Catalog.Domain.Countries;
using Visanion.Modules.Catalog.Domain.OnboardingQuestions;
using Visanion.Modules.Catalog.Domain.PromptVersions;
using Visanion.Modules.Catalog.Domain.Questions;
using Visanion.Modules.Catalog.Domain.VisaTypes;

internal static class TestData
{
    public static readonly DateTime CreatedOnUtc = new(2025, 12, 1, 0, 0, 0, DateTimeKind.Utc);

    public static IReadOnlyDictionary<string, string> English(string text) =>
        new Dictionary<string, string> { ["en"] = text };
}

internal sealed class FakeUnitOfWork : IUnitOfWork
{
    public int SaveCount { get; private set; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SaveCount++;
        return Task.FromResult(0);
    }
}

internal sealed class FakeCountryRepository : ICountryRepository
{
    private readonly List<Country> _countries = [];

    public IReadOnlyCollection<Country> Countries => _countries;

    public Country Add(string code)
    {
        var country = Country.Create(code, TestData.English(code), TestData.CreatedOnUtc);
        _countries.Add(country);
        return country;
    }

    public Task<Country?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_countries.SingleOrDefault(country => country.Id == id));

    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_countries.Exists(country => country.Id == id));

    public Task<bool> IsCodeTakenAsync(string code, CancellationToken cancellationToken = default) =>
        Task.FromResult(_countries.Exists(country => country.Code == code));

    public void Insert(Country country) => _countries.Add(country);
}

internal sealed class FakeVisaTypeRepository : IVisaTypeRepository
{
    private readonly List<VisaType> _visaTypes = [];

    public IReadOnlyCollection<VisaType> VisaTypes => _visaTypes;

    public VisaType Add(Guid countryId, string code)
    {
        var visaType = VisaType.Create(countryId, code, TestData.English(code), TestData.CreatedOnUtc);
        _visaTypes.Add(visaType);
        return visaType;
    }

    public Task<VisaType?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_visaTypes.SingleOrDefault(visaType => visaType.Id == id));

    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_visaTypes.Exists(visaType => visaType.Id == id));

    public Task<bool> IsCodeTakenAsync(Guid countryId, string code, CancellationToken cancellationToken = default) =>
        Task.FromResult(_visaTypes.Exists(visaType => visaType.CountryId == countryId && visaType.Code == code));

    public void Insert(VisaType visaType) => _visaTypes.Add(visaType);
}

internal sealed class FakeQuestionRepository : IQuestionRepository
{
    private readonly List<Question> _questions = [];

    public IReadOnlyCollection<Question> Questions => _questions;

    public Question Add(Guid visaTypeId)
    {
        var question = Question.Create(visaTypeId, 1, TestData.English("What is the purpose of your trip?"), TestData.CreatedOnUtc);
        _questions.Add(question);
        return question;
    }

    public Task<Question?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_questions.SingleOrDefault(question => question.Id == id));

    public void Insert(Question question) => _questions.Add(question);
}

internal sealed class FakePromptVersionRepository : IPromptVersionRepository
{
    private readonly List<PromptVersion> _versions = [];

    public IReadOnlyCollection<PromptVersion> Versions => _versions;

    public PromptVersion AddDraft(Guid visaTypeId, int version, PromptPurpose purpose = PromptPurpose.InterviewConsul)
    {
        var promptVersion = PromptVersion.Draft(purpose, visaTypeId, version, "You are a consular officer.", "Initial", TestData.CreatedOnUtc);
        _versions.Add(promptVersion);
        return promptVersion;
    }

    public Task<PromptVersion?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_versions.SingleOrDefault(version => version.Id == id));

    public Task<PromptVersion?> GetActiveAsync(PromptPurpose purpose, Guid visaTypeId, CancellationToken cancellationToken = default) =>
        Task.FromResult(_versions.SingleOrDefault(version =>
            version.Purpose == purpose && version.VisaTypeId == visaTypeId && version.Status == PromptVersionStatus.Active));

    public Task<int> GetLastVersionNumberAsync(PromptPurpose purpose, Guid visaTypeId, CancellationToken cancellationToken = default) =>
        Task.FromResult(_versions
            .Where(version => version.Purpose == purpose && version.VisaTypeId == visaTypeId)
            .Select(version => version.Version)
            .DefaultIfEmpty(0)
            .Max());

    public void Insert(PromptVersion promptVersion) => _versions.Add(promptVersion);
}

internal sealed class FakeOnboardingQuestionRepository : IOnboardingQuestionRepository
{
    private readonly List<OnboardingQuestion> _questions = [];

    public IReadOnlyCollection<OnboardingQuestion> Questions => _questions;

    public OnboardingQuestion Add(Guid visaTypeId, string key)
    {
        var question = OnboardingQuestion.Create(
            visaTypeId,
            key,
            OnboardingAnswerType.Text,
            isRequired: true,
            sortOrder: 1,
            TestData.English("Which university admitted you?"),
            TestData.CreatedOnUtc);
        _questions.Add(question);
        return question;
    }

    public Task<OnboardingQuestion?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_questions.SingleOrDefault(question => question.Id == id));

    public Task<bool> IsKeyTakenAsync(Guid visaTypeId, string key, CancellationToken cancellationToken = default) =>
        Task.FromResult(_questions.Exists(question => question.VisaTypeId == visaTypeId && question.Key == key));

    public void Insert(OnboardingQuestion question) => _questions.Add(question);
}
