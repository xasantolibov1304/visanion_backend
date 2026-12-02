namespace Visanion.Modules.Documents.UnitTests;

using System.Data.Common;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.Options;
using Visanion.Common.Application.Ai;
using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.EventBus;
using Visanion.Common.Application.Files;
using Visanion.Common.Domain;
using Visanion.Modules.Documents.Application;
using Visanion.Modules.Documents.Application.Abstractions.Auditing;
using Visanion.Modules.Documents.Application.Abstractions.Authentication;
using Visanion.Modules.Documents.Application.Abstractions.Billing;
using Visanion.Modules.Documents.Application.Abstractions.Catalog;
using Visanion.Modules.Documents.Application.Abstractions.Data;
using Visanion.Modules.Documents.Application.Abstractions.Events;
using Visanion.Modules.Documents.Application.Abstractions.Users;
using Visanion.Modules.Documents.Domain.DocumentChecks;
using Visanion.Modules.Documents.Domain.Documents;
using Visanion.Modules.Documents.Domain.DocumentUsages;
using Visanion.Modules.Documents.Domain.ExtractedFields;

internal static class TestData
{
    public static readonly DateTime UploadedOnUtc = new(2026, 1, 1, 8, 0, 0, DateTimeKind.Utc);
    public static readonly Guid ExtractionPromptVersionId = Guid.NewGuid();
    public static readonly Guid CheckPromptVersionId = Guid.NewGuid();
    public static readonly byte[] Pdf = [.. "%PDF-1.7 sample"u8];

    public static IOptions<DocumentOptions> Options() =>
        Microsoft.Extensions.Options.Options.Create(new DocumentOptions
        {
            FileRetentionDays = 30,
            DownloadUrlMinutes = 5,
            ExtractionMaxOutputTokens = 1500,
            CheckMaxOutputTokens = 3000,
            MaxAttempts = 2,
            PurgeBatchSize = 10
        });

    public static IReadOnlyList<ModelChunk> Reply(string json) =>
        [ModelChunk.Text(json), ModelChunk.Completed(FakeLanguageModel.Usage)];
}

internal sealed class FakeCurrentUser : ICurrentUser
{
    public Guid UserId { get; set; } = Guid.NewGuid();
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

internal sealed class FakeEventOutbox(FakeUnitOfWork unitOfWork) : IEventOutbox
{
    private readonly List<IIntegrationEvent> _events = [];

    public IReadOnlyCollection<IIntegrationEvent> Events => _events;

    public void Add(IIntegrationEvent integrationEvent)
    {
        if (unitOfWork.SaveCount > 0)
        {
            throw new InvalidOperationException("Integration events must be added before saving");
        }

        _events.Add(integrationEvent);
    }
}

internal sealed class FakeTimeZoneContext : ITimeZoneContext
{
    public DateOnly TodayDate { get; set; } = new(2026, 1, 1);

    public DateOnly Today() => TodayDate;

    public DateTime ToLocal(DateTime utcDateTime) => utcDateTime;

    public DateTime StartOfTodayUtc() => TodayDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
}

internal sealed class FakeDocumentRepository : IDocumentRepository
{
    private readonly List<Document> _documents = [];

    public IReadOnlyCollection<Document> Documents => _documents;

    public Document AddPending(Guid userId, string kind = "passport", string visaTypeCode = "F-1")
    {
        var document = Document.Upload(
            userId,
            "US",
            visaTypeCode,
            kind,
            "passport.pdf",
            "application/pdf",
            TestData.Pdf.Length,
            TestData.UploadedOnUtc.AddDays(30),
            TestData.UploadedOnUtc);

        _documents.Add(document);
        return document;
    }

    public Document AddReady(Guid userId, string kind, params (DocumentField Field, string Value)[] fields)
    {
        var document = AddPending(userId, kind);
        document.CompleteAnalysis(
            TestData.ExtractionPromptVersionId,
            true,
            fields.Select(field => ExtractedField.Create(field.Field, field.Value)),
            TestData.UploadedOnUtc);

        return document;
    }

    public Task<Document?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_documents.SingleOrDefault(document => document.Id == id));

    public Task<int> CountUploadedSinceAsync(Guid userId, DateTime sinceUtc, CancellationToken cancellationToken = default) =>
        Task.FromResult(_documents.Count(document =>
            document.UserId == userId
            && document.UploadedOnUtc >= sinceUtc
            && document.Status != DocumentStatus.Failed));

    public Task<bool> HasKindAsync(
        Guid userId,
        string countryCode,
        string visaTypeCode,
        string kind,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(_documents.Exists(document => document.UserId == userId
                                                      && document.CountryCode == countryCode
                                                      && document.VisaTypeCode == visaTypeCode
                                                      && document.Kind == kind
                                                      && document.Status != DocumentStatus.Failed));

    public Task<IReadOnlyList<Guid>> GetReadyIdsAsync(
        Guid userId,
        string countryCode,
        string visaTypeCode,
        CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Guid>>(
        [
            .. _documents
                .Where(document => document.UserId == userId
                                   && document.CountryCode == countryCode
                                   && document.VisaTypeCode == visaTypeCode
                                   && document.Status == DocumentStatus.Ready)
                .Select(document => document.Id)
        ]);

    public Task<IReadOnlyList<Guid>> GetIdsWithExpiredFilesAsync(
        DateTime utcNow,
        int limit,
        CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Guid>>(
        [
            .. _documents
                .Where(document => document.HasFile && document.FileExpiresOnUtc <= utcNow)
                .Select(document => document.Id)
                .Take(limit)
        ]);

    public void Insert(Document document) => _documents.Add(document);

    public void Remove(Document document) => _documents.Remove(document);

    public Task<IReadOnlyList<string>> GetStoredFileKeysAsync(Guid userId, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<string>>(
            [.. _documents.Where(document => document.UserId == userId && document.HasFile).Select(document => document.StorageKey)]);

    public Task RemoveAllForUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        _documents.RemoveAll(item => item.UserId == userId);
        return Task.CompletedTask;
    }
}

internal sealed class FakeDocumentCheckRepository : IDocumentCheckRepository
{
    private readonly List<DocumentCheck> _checks = [];

    public IReadOnlyCollection<DocumentCheck> Checks => _checks;

    public Task<DocumentCheck?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_checks.SingleOrDefault(check => check.Id == id));

    public Task<bool> HasPendingAsync(Guid userId, CancellationToken cancellationToken = default) =>
        Task.FromResult(_checks.Exists(check => check.UserId == userId && check.IsPending));

    public Task<int> CountRequestedSinceAsync(Guid userId, DateTime sinceUtc, CancellationToken cancellationToken = default) =>
        Task.FromResult(_checks.Count(check =>
            check.UserId == userId
            && check.RequestedOnUtc >= sinceUtc
            && check.Status != DocumentCheckStatus.Failed));

    public void Insert(DocumentCheck check) => _checks.Add(check);

    public Task RemoveAllForUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        _checks.RemoveAll(item => item.UserId == userId);
        return Task.CompletedTask;
    }
}

internal sealed class FakeUsersService : IUsersService
{
    public HashSet<Guid> UsersWithConsent { get; } = [];

    public Task<bool> HasAiProcessingConsentAsync(Guid userId, CancellationToken cancellationToken = default) =>
        Task.FromResult(UsersWithConsent.Contains(userId));
}

internal sealed class FakeCatalogService : ICatalogService
{
    private static readonly Error Unavailable = Error.NotFound("PromptVersion.ActiveNotFound", "Not found", "Topilmadi", "Не найдено");

    public bool HasExtractionPrompt { get; set; } = true;

    public bool HasCheckPrompt { get; set; } = true;

    public Dictionary<string, DocumentTypeTerms> DocumentTypes { get; } = new()
    {
        ["passport"] = new DocumentTypeTerms("Passport", AllowsMultipleFiles: false),
        ["i20-form"] = new DocumentTypeTerms("I-20 Form", AllowsMultipleFiles: false),
        ["financial-documents"] = new DocumentTypeTerms("Financial documents", AllowsMultipleFiles: true)
    };

    public Task<Result<DocumentTypeTerms>> GetDocumentTypeAsync(string code, CancellationToken cancellationToken = default) =>
        Task.FromResult(DocumentTypes.TryGetValue(code, out var terms)
            ? Result.Success(terms)
            : Result.Failure<DocumentTypeTerms>(Unavailable));

    public Task<Result<DocumentPrompt>> GetActiveExtractionPromptAsync(
        string countryCode,
        string visaTypeCode,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(HasExtractionPrompt
            ? new DocumentPrompt(TestData.ExtractionPromptVersionId, "Read the {{document_kind}} for {{visa_type}} in {{country}}.")
            : Result.Failure<DocumentPrompt>(Unavailable));

    public Task<Result<DocumentPrompt>> GetActiveCheckPromptAsync(
        string countryCode,
        string visaTypeCode,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(HasCheckPrompt
            ? new DocumentPrompt(TestData.CheckPromptVersionId, "Check {{visa_type}} documents in {{language}}.")
            : Result.Failure<DocumentPrompt>(Unavailable));
}

internal sealed class FakeBillingService : IBillingService
{
    public DocumentAllowance Allowance { get; set; } = new(true, 2, 1, 1, 1);

    public Task<Result<DocumentAllowance>> GetDocumentAllowanceAsync(Guid userId, CancellationToken cancellationToken = default) =>
        Task.FromResult(Result.Success(Allowance));
}

internal sealed class FakeDocumentUsageRepository : IDocumentUsageRepository
{
    private readonly Dictionary<Guid, DocumentUsage> _usages = [];

    public IReadOnlyCollection<DocumentUsage> Usages => _usages.Values;

    public DocumentUsage Add(Guid userId, int uploadsUsed = 0, int checksUsed = 0)
    {
        var usage = DocumentUsage.Start(userId, TestData.UploadedOnUtc);
        usage.UploadsUsed = uploadsUsed;
        usage.ChecksUsed = checksUsed;
        _usages[userId] = usage;
        return usage;
    }

    public DocumentUsage? Of(Guid userId) => _usages.GetValueOrDefault(userId);

    public Task<DocumentUsage?> GetAsync(Guid userId, CancellationToken cancellationToken = default) =>
        Task.FromResult(_usages.GetValueOrDefault(userId));

    public void Insert(DocumentUsage usage) => _usages[usage.UserId] = usage;

    public Task RemoveForUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        _usages.Remove(userId);
        return Task.CompletedTask;
    }
}

internal sealed class FakeFileStorage : IFileStorage
{
    public Dictionary<string, StoredFile> Files { get; } = [];

    public Task UploadAsync(string key, StoredFile file, CancellationToken cancellationToken = default)
    {
        Files[key] = file;
        return Task.CompletedTask;
    }

    public Task<StoredFile?> DownloadAsync(string key, CancellationToken cancellationToken = default) =>
        Task.FromResult(Files.GetValueOrDefault(key));

    public Task DeleteAsync(string key, CancellationToken cancellationToken = default)
    {
        Files.Remove(key);
        return Task.CompletedTask;
    }

    public Task<Uri> GetDownloadUrlAsync(string key, TimeSpan lifetime, CancellationToken cancellationToken = default) =>
        Task.FromResult(new Uri($"https://storage.test/{key}"));
}

internal sealed class FakeLanguageModel : ILanguageModel
{
    public static readonly ModelUsage Usage = new("fake-model", 900, 120, 0, 0);

    private readonly List<ModelRequest> _requests = [];
    private readonly Queue<IReadOnlyList<ModelChunk>> _replies = [];

    public IReadOnlyCollection<ModelRequest> Requests => _requests;

    public void Enqueue(params IReadOnlyList<ModelChunk>[] replies)
    {
        foreach (var reply in replies)
        {
            _replies.Enqueue(reply);
        }
    }

    public Task<Result<ModelReply>> CompleteAsync(ModelRequest request, CancellationToken cancellationToken = default) =>
        ModelReplies.CollectAsync(StreamAsync(request, cancellationToken), cancellationToken);

    public async IAsyncEnumerable<ModelChunk> StreamAsync(
        ModelRequest request,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _requests.Add(request);

        foreach (var chunk in _replies.Dequeue())
        {
            await Task.Yield();
            yield return chunk;
        }
    }
}

internal sealed class FakeAuditLog(FakeUnitOfWork unitOfWork) : IAuditLog
{
    private readonly List<(Guid UserId, string Resource, Guid ResourceId)> _views = [];

    public IReadOnlyCollection<(Guid UserId, string Resource, Guid ResourceId)> Views => _views;

    public void RecordView(Guid userId, string resource, Guid resourceId)
    {
        if (unitOfWork.SaveCount > 0)
        {
            throw new InvalidOperationException("Audit records must be added before saving");
        }

        _views.Add((userId, resource, resourceId));
    }
}

public sealed class DatabaseReachedException : Exception;

internal sealed class FakeDbConnectionFactory(FakeUnitOfWork unitOfWork) : IDbConnectionFactory
{
    public int SaveCountWhenOpened { get; private set; } = -1;

    public ValueTask<DbConnection> OpenConnectionAsync(CancellationToken cancellationToken = default)
    {
        SaveCountWhenOpened = unitOfWork.SaveCount;
        throw new DatabaseReachedException();
    }
}
