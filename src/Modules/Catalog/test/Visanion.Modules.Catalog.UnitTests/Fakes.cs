namespace Visanion.Modules.Catalog.UnitTests;

using Visanion.Common.Application.Files;
using Visanion.Modules.Catalog.Application.Abstractions.Data;
using Visanion.Modules.Catalog.Domain.Countries;
using Visanion.Modules.Catalog.Domain.DocumentTypes;
using Visanion.Modules.Catalog.Domain.PromptVersions;
using Visanion.Modules.Catalog.Domain.Questions;
using Visanion.Modules.Catalog.Domain.SuccessStories;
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
        var visaType = VisaType.Create(countryId, code, TestData.English(code), [], TestData.CreatedOnUtc);
        _visaTypes.Add(visaType);
        return visaType;
    }

    public Task<VisaType?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_visaTypes.SingleOrDefault(visaType => visaType.Id == id));

    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_visaTypes.Exists(visaType => visaType.Id == id));

    public Task<bool> IsCodeTakenAsync(Guid countryId, string code, CancellationToken cancellationToken = default) =>
        Task.FromResult(_visaTypes.Exists(visaType => visaType.CountryId == countryId && visaType.Code == code));

    public Task<bool> AnyRequiresDocumentTypeAsync(string documentTypeCode, CancellationToken cancellationToken = default) =>
        Task.FromResult(_visaTypes.Exists(visaType => visaType.RequiredDocumentTypes.Contains(documentTypeCode)));

    public void Insert(VisaType visaType) => _visaTypes.Add(visaType);
}

internal sealed class FakeDocumentTypeRepository : IDocumentTypeRepository
{
    private readonly List<DocumentType> _documentTypes = [];

    public FakeDocumentTypeRepository(params string[] codes)
    {
        foreach (var code in codes)
        {
            Add(code);
        }
    }

    public IReadOnlyCollection<DocumentType> DocumentTypes => _documentTypes;

    public DocumentType Add(string code)
    {
        var documentType = DocumentType.Create(code, DocumentCategory.Main, 0, false, TestData.English(code), TestData.CreatedOnUtc);
        _documentTypes.Add(documentType);
        return documentType;
    }

    public Task<DocumentType?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_documentTypes.SingleOrDefault(documentType => documentType.Id == id));

    public Task<bool> IsCodeTakenAsync(string code, CancellationToken cancellationToken = default) =>
        Task.FromResult(_documentTypes.Exists(documentType => documentType.Code == code));

    public Task<bool> AllExistAsync(IReadOnlyCollection<string> codes, CancellationToken cancellationToken = default) =>
        Task.FromResult(codes.All(code => _documentTypes.Exists(documentType => documentType.Code == code)));

    public void Insert(DocumentType documentType) => _documentTypes.Add(documentType);

    public void Remove(DocumentType documentType) => _documentTypes.Remove(documentType);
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

    public void Remove(PromptVersion promptVersion) => _versions.Remove(promptVersion);

    public Task<int> GetLastVersionNumberAsync(PromptPurpose purpose, Guid visaTypeId, CancellationToken cancellationToken = default) =>
        Task.FromResult(_versions
            .Where(version => version.Purpose == purpose && version.VisaTypeId == visaTypeId)
            .Select(version => version.Version)
            .DefaultIfEmpty(0)
            .Max());

    public void Insert(PromptVersion promptVersion) => _versions.Add(promptVersion);
}

internal sealed class FakeSuccessStoryRepository : ISuccessStoryRepository
{
    private readonly List<SuccessStory> _stories = [];

    public IReadOnlyCollection<SuccessStory> Stories => _stories;

    public SuccessStory Add(Guid visaTypeId, bool isPublished = true)
    {
        var story = SuccessStory.Create(visaTypeId, 1, true, isPublished, TestData.CreatedOnUtc).Data;
        story.Rewrite(TestData.English("Tashkent"), TestData.English("Visa approved"), TestData.English("Practised for two weeks."));
        _stories.Add(story);
        return story;
    }

    public Task<SuccessStory?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_stories.SingleOrDefault(story => story.Id == id));

    public void Insert(SuccessStory successStory) => _stories.Add(successStory);

    public void Remove(SuccessStory successStory) => _stories.Remove(successStory);
}

internal sealed class FakeFileStorage(FakeUnitOfWork unitOfWork) : IFileStorage
{
    private readonly Dictionary<string, StoredFile> _files = [];
    private readonly List<string> _deleted = [];

    public IReadOnlyDictionary<string, StoredFile> Files => _files;

    public IReadOnlyCollection<string> Deleted => _deleted;

    public void Put(string key) => _files[key] = new StoredFile([1], "image/png");

    public Task UploadAsync(string key, StoredFile file, CancellationToken cancellationToken = default)
    {
        EnsureNotSaved();
        _files[key] = file;
        return Task.CompletedTask;
    }

    public Task<StoredFile?> DownloadAsync(string key, CancellationToken cancellationToken = default) =>
        Task.FromResult(_files.GetValueOrDefault(key));

    public Task DeleteAsync(string key, CancellationToken cancellationToken = default)
    {
        EnsureNotSaved();
        _files.Remove(key);
        _deleted.Add(key);
        return Task.CompletedTask;
    }

    public Task<Uri> GetDownloadUrlAsync(string key, TimeSpan lifetime, CancellationToken cancellationToken = default) =>
        Task.FromResult(new Uri($"https://storage.test/{key}"));

    private void EnsureNotSaved()
    {
        if (unitOfWork.SaveCount > 0)
        {
            throw new InvalidOperationException("File storage was changed after SaveChangesAsync.");
        }
    }
}
