namespace Visanion.Modules.Interviews.UnitTests;

using System.Collections.Concurrent;
using System.Data.Common;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.Options;
using Visanion.Common.Application.Ai;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.EventBus;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Auditing;
using Visanion.Modules.Interviews.Application.Abstractions.Authentication;
using Visanion.Modules.Interviews.Application.Abstractions.Billing;
using Visanion.Modules.Interviews.Application.Abstractions.Catalog;
using Visanion.Modules.Interviews.Application.Abstractions.Data;
using Visanion.Modules.Interviews.Application.Abstractions.Documents;
using Visanion.Modules.Interviews.Application.Abstractions.Events;
using Visanion.Modules.Interviews.Application.Abstractions.Users;
using Visanion.Modules.Interviews.Application.FeedbackReports.DiscussMyFeedback;
using Visanion.Modules.Interviews.Application.Interviews;
using Visanion.Modules.Interviews.Application.Interviews.RunLiveInterview;
using Visanion.Modules.Interviews.Application.Abstractions.Speech;
using Visanion.Modules.Interviews.Domain.FeedbackReports;
using Visanion.Modules.Interviews.Domain.Interviews;
using Visanion.Modules.Interviews.Domain.SocketTickets;
using Visanion.Modules.Interviews.Domain.Testimonials;

internal static class TestData
{
    public static readonly DateTime StartedOnUtc = new(2026, 1, 1, 8, 0, 0, DateTimeKind.Utc);
    public static readonly Guid PromptVersionId = Guid.NewGuid();
    public static readonly Guid FeedbackPromptVersionId = Guid.NewGuid();
    public static readonly Guid FeedbackDiscussionPromptVersionId = Guid.NewGuid();

    public static IOptions<InterviewOptions> Options(int maxTurns = 3, int minTurns = 1) =>
        Microsoft.Extensions.Options.Options.Create(new InterviewOptions
        {
            MinTurns = minTurns,
            MaxTurns = maxTurns,
            ReplyMaxOutputTokens = 300,
            FeedbackMaxOutputTokens = 3000,
            FeedbackMaxAttempts = 2
        });

    public static async Task<List<T>> ToListAsync<T>(IAsyncEnumerable<T> items)
    {
        List<T> list = [];
        await foreach (var item in items)
        {
            list.Add(item);
        }

        return list;
    }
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

internal sealed class FakeInterviewRepository : IInterviewRepository
{
    private readonly List<Interview> _interviews = [];

    public IReadOnlyCollection<Interview> Interviews => _interviews;

    public Interview AddInProgress(Guid userId, int maxTurns = 3, bool firstQuestionAsked = true, int minTurns = 1)
    {
        var interview = Interview.StartWithAi(
            userId,
            "US",
            "F-1",
            "en",
            "uz",
            InterviewDifficulty.Normal,
            InterviewMode.Text,
            TestData.PromptVersionId,
            minTurns,
            maxTurns,
            TestData.StartedOnUtc);

        if (firstQuestionAsked)
        {
            interview.AskQuestion(interview.CurrentTurn.Id, "Why do you want to study in the US?", TestData.StartedOnUtc);
        }

        _interviews.Add(interview);
        return interview;
    }

    public Task<Interview?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_interviews.SingleOrDefault(interview => interview.Id == id));

    public Task<bool> HasInProgressAsync(Guid userId, CancellationToken cancellationToken = default) =>
        Task.FromResult(_interviews.Exists(interview => interview.UserId == userId && interview.IsInProgress));

    public Interview AddFinished(Guid userId)
    {
        var interview = AddInProgress(userId);
        interview.Finish(TestData.StartedOnUtc.AddHours(1));
        return interview;
    }

    public Task<Interview?> GetLatestFinishedAsync(Guid userId, CancellationToken cancellationToken = default) =>
        Task.FromResult(_interviews
            .Where(interview => interview.UserId == userId && interview.Status == InterviewStatus.Finished)
            .MaxBy(interview => interview.FinishedOnUtc));

    public void Insert(Interview interview) => _interviews.Add(interview);

    public Task RemoveAllForUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        _interviews.RemoveAll(item => item.UserId == userId);
        return Task.CompletedTask;
    }
}

internal sealed class FakeUsersService : IUsersService
{
    public Dictionary<Guid, ApplicantProfile> Profiles { get; } = [];

    public ApplicantProfile AddProfile(Guid userId, bool hasConsent = true)
    {
        var profile = new ApplicantProfile(
            "UZ",
            hasConsent,
            new ApplicantOnboarding("Submitted", "Scheduled", new DateOnly(2026, 2, 10), ["I20"], "FirstTime", null, null, "Intermediate", ["Nervousness"]));

        Profiles[userId] = profile;
        return profile;
    }

    public Task<Result<ApplicantProfile>> GetApplicantProfileAsync(Guid userId, CancellationToken cancellationToken = default) =>
        Task.FromResult(Profiles.TryGetValue(userId, out var profile)
            ? Result.Success(profile)
            : Result.Failure<ApplicantProfile>(Error.NotFound("User.NotFound", "Not found", "Topilmadi", "Не найдено")));

    public Dictionary<Guid, string> PublicNames { get; } = [];

    public Task<Result<string>> GetPublicNameAsync(Guid userId, CancellationToken cancellationToken = default) =>
        Task.FromResult(PublicNames.TryGetValue(userId, out var name)
            ? Result.Success(name)
            : Result.Failure<string>(Error.NotFound("User.NotFound", "Not found", "Topilmadi", "Не найдено")));
}

internal sealed class FakeCatalogService : ICatalogService
{
    public bool IsVisaTypeAvailable { get; set; } = true;

    public string PromptText { get; set; } = "Consul for {{visa_type}}. Profile:\n{{profile}}\nQuestions:\n{{questions}}";

    public Task<Result<ConsulPrompt>> GetActiveConsulPromptAsync(
        string countryCode,
        string visaTypeCode,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(Prompt());

    public bool HasFeedbackPrompt { get; set; } = true;

    public Task<Result<ConsulPrompt>> GetActiveFeedbackPromptAsync(
        string countryCode,
        string visaTypeCode,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(HasFeedbackPrompt
            ? new ConsulPrompt(TestData.FeedbackPromptVersionId, "Feedback in {{feedback_language}} for {{visa_type}}")
            : Result.Failure<ConsulPrompt>(Unavailable));

    public bool HasFeedbackDiscussionPrompt { get; set; } = true;

    public Task<Result<ConsulPrompt>> GetActiveFeedbackDiscussionPromptAsync(
        string countryCode,
        string visaTypeCode,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(HasFeedbackDiscussionPrompt
            ? new ConsulPrompt(TestData.FeedbackDiscussionPromptVersionId, "Coach in {{feedback_language}} for {{visa_type}}")
            : Result.Failure<ConsulPrompt>(Unavailable));

    public Task<Result<ConsulPrompt>> GetPromptAsync(Guid promptVersionId, CancellationToken cancellationToken = default) =>
        Task.FromResult(Prompt());

    public Task<Result<IReadOnlyList<string>>> GetQuestionsAsync(
        string countryCode,
        string visaTypeCode,
        string language,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(IsVisaTypeAvailable
            ? Result.Success<IReadOnlyList<string>>(["What will you study?", "Who pays for your studies?"])
            : Result.Failure<IReadOnlyList<string>>(Unavailable));

    public Dictionary<string, IReadOnlyDictionary<string, string>> VisaTypeNames { get; } = [];

    public Task<Result<IReadOnlyDictionary<string, string>>> GetVisaTypeNamesAsync(
        string countryCode,
        string locale,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(VisaTypeNames.TryGetValue(countryCode, out var names)
            ? Result.Success(names)
            : Result.Failure<IReadOnlyDictionary<string, string>>(Unavailable));

    private static readonly Error Unavailable = Error.NotFound("VisaType.NotFound", "Not found", "Topilmadi", "Не найдено");

    private Result<ConsulPrompt> Prompt() =>
        IsVisaTypeAvailable
            ? new ConsulPrompt(TestData.PromptVersionId, PromptText)
            : Result.Failure<ConsulPrompt>(Unavailable);
}

internal sealed class FakeBillingService : IBillingService
{
    public InterviewAllowance Allowance { get; set; } = new(true, 2);

    public Task<Result<InterviewAllowance>> GetInterviewAllowanceAsync(Guid userId, CancellationToken cancellationToken = default) =>
        Task.FromResult(Result.Success(Allowance));

    public FeedbackDiscussionAllowance DiscussionAllowance { get; set; } = new(2, 5);

    public Task<Result<FeedbackDiscussionAllowance>> GetFeedbackDiscussionAllowanceAsync(
        Guid userId,
        Guid interviewId,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(Result.Success(DiscussionAllowance));
}

internal sealed class FakeDocumentsService : IDocumentsService
{
    public List<ApplicantDocument> Documents { get; } = [];

    public Task<IReadOnlyList<ApplicantDocument>> GetApplicantDocumentsAsync(
        Guid userId,
        string countryCode,
        string visaTypeCode,
        CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<ApplicantDocument>>(Documents);
}

internal sealed class FakeLanguageModel : ILanguageModel
{
    public static readonly ModelUsage Usage = new("fake-model", 120, 15, 80, 0);

    private readonly List<ModelRequest> _requests = [];

    public IReadOnlyCollection<ModelRequest> Requests => _requests;

    public List<ModelChunk> Script { get; set; } =
    [
        ModelChunk.Text("Who will "),
        ModelChunk.Text("pay for your studies?"),
        ModelChunk.Completed(Usage)
    ];

    public Task<Result<ModelReply>> CompleteAsync(ModelRequest request, CancellationToken cancellationToken = default) =>
        ModelReplies.CollectAsync(StreamAsync(request, cancellationToken), cancellationToken);

    public async IAsyncEnumerable<ModelChunk> StreamAsync(
        ModelRequest request,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _requests.Add(request);

        foreach (var chunk in Script)
        {
            await Task.Yield();
            yield return chunk;
        }
    }
}

internal sealed class FakeFeedbackReportRepository : IFeedbackReportRepository
{
    private readonly List<FeedbackReport> _reports = [];

    public IReadOnlyCollection<FeedbackReport> Reports => _reports;

    public Task<FeedbackReport?> GetPendingByInterviewIdAsync(Guid interviewId, CancellationToken cancellationToken = default) =>
        Task.FromResult(_reports.SingleOrDefault(report => report.InterviewId == interviewId && report.IsPending));

    public Task<FeedbackReport?> GetLatestByInterviewIdAsync(Guid interviewId, CancellationToken cancellationToken = default) =>
        Task.FromResult(_reports.LastOrDefault(report => report.InterviewId == interviewId));

    public void Insert(FeedbackReport report) => _reports.Add(report);
}

internal sealed class FakeLiveConsul : ILiveConsul
{
    public List<LiveConsulEvent> Script { get; } = [];

    public bool IsAvailable { get; set; } = true;

    public bool KeepsOpen { get; set; }

    public LiveConsulSetup? Setup { get; private set; }

    public List<byte[]> ReceivedAudio { get; } = [];

    public List<string> DeclinedConclusions { get; } = [];

    public List<(string CallId, int WarningsLeft, bool ReplyAlreadySpoken)> AcknowledgedWarnings { get; } = [];

    public Task<Result<ILiveConsulSession>> ConnectAsync(LiveConsulSetup setup, CancellationToken cancellationToken = default)
    {
        Setup = setup;

        return Task.FromResult(IsAvailable
            ? Result.Success<ILiveConsulSession>(new Session(this))
            : Result.Failure<ILiveConsulSession>(InterviewErrors.SpeechUnavailable));
    }

    private sealed class Session(FakeLiveConsul consul) : ILiveConsulSession
    {
        public Task SendAudioAsync(ReadOnlyMemory<byte> pcm, CancellationToken cancellationToken = default)
        {
            consul.ReceivedAudio.Add(pcm.ToArray());
            return Task.CompletedTask;
        }

        public async IAsyncEnumerable<LiveConsulEvent> ReadEventsAsync(
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            foreach (var liveEvent in consul.Script)
            {
                await Task.Yield();
                yield return liveEvent;
            }

            if (consul.KeepsOpen)
            {
                await Task.Delay(Timeout.Infinite, cancellationToken);
            }
        }

        public Task DeclineConclusionAsync(string callId, CancellationToken cancellationToken = default)
        {
            consul.DeclinedConclusions.Add(callId);
            return Task.CompletedTask;
        }

        public Task AcknowledgeWarningAsync(
            string callId,
            int warningsLeft,
            bool replyAlreadySpoken,
            CancellationToken cancellationToken = default)
        {
            consul.AcknowledgedWarnings.Add((callId, warningsLeft, replyAlreadySpoken));
            return Task.CompletedTask;
        }

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }
}

internal sealed class FakeLiveInterviewChannel : ILiveInterviewChannel
{
    public List<byte[]> ApplicantAudio { get; } = [];

    public bool ApplicantLeaves { get; set; }

    public List<LiveInterviewEvent> Events { get; } = [];

    public List<byte[]> ConsulAudio { get; } = [];

    public async IAsyncEnumerable<byte[]> ReadApplicantAudioAsync(
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        foreach (var chunk in ApplicantAudio)
        {
            yield return chunk;
        }

        if (!ApplicantLeaves)
        {
            await Task.Delay(Timeout.Infinite, cancellationToken);
        }
    }

    public Task SendConsulAudioAsync(byte[] pcm, CancellationToken cancellationToken = default)
    {
        ConsulAudio.Add(pcm);
        return Task.CompletedTask;
    }

    public Task SendEventAsync(LiveInterviewEvent liveEvent, CancellationToken cancellationToken = default)
    {
        Events.Add(liveEvent);
        return Task.CompletedTask;
    }
}

internal sealed class FakeFeedbackDiscussionChannel : IFeedbackDiscussionChannel
{
    public List<byte[]> ApplicantAudio { get; } = [];

    public bool ApplicantLeaves { get; set; }

    public List<FeedbackDiscussionEvent> Events { get; } = [];

    public List<byte[]> ConsulAudio { get; } = [];

    public async IAsyncEnumerable<byte[]> ReadApplicantAudioAsync(
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        foreach (var chunk in ApplicantAudio)
        {
            yield return chunk;
        }

        if (!ApplicantLeaves)
        {
            await Task.Delay(Timeout.Infinite, cancellationToken);
        }
    }

    public Task SendConsulAudioAsync(byte[] pcm, CancellationToken cancellationToken = default)
    {
        ConsulAudio.Add(pcm);
        return Task.CompletedTask;
    }

    public Task SendEventAsync(FeedbackDiscussionEvent discussionEvent, CancellationToken cancellationToken = default)
    {
        Events.Add(discussionEvent);
        return Task.CompletedTask;
    }
}

internal sealed class FakeSpeechToText : ISpeechToText
{
    public Result<Transcript> Result { get; set; } = new Transcript("  I want to study data science.  ", FakeLanguageModel.Usage);

    public int CallCount { get; private set; }

    public Task<Result<Transcript>> TranscribeAsync(
        SpeechAudio audio,
        string language,
        CancellationToken cancellationToken = default)
    {
        CallCount++;
        return Task.FromResult(Result);
    }
}

internal sealed class FakeTextToSpeech : ITextToSpeech
{
    public string? SpokenText { get; private set; }

    public Task<Result<SynthesizedSpeech>> SynthesizeAsync(
        string text,
        string language,
        CancellationToken cancellationToken = default)
    {
        SpokenText = text;
        return Task.FromResult(Result.Success(new SynthesizedSpeech([1, 2, 3], "audio/wav", FakeLanguageModel.Usage)));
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

internal sealed class FakeSocketTicketRepository : ISocketTicketRepository
{
    private readonly ConcurrentDictionary<Guid, SocketTicket> _tickets = new();
    private TaskCompletionSource? _readersArrived;
    private int _readersToAwait;

    public IReadOnlyCollection<SocketTicket> Tickets => [.. _tickets.Values];

    public void HoldReadsUntil(int readers)
    {
        _readersToAwait = readers;
        _readersArrived = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
    }

    public async Task<SocketTicket?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default)
    {
        var ticket = _tickets.Values.SingleOrDefault(item => item.TokenHash == tokenHash);

        if (_readersArrived is { } readersArrived)
        {
            if (Interlocked.Decrement(ref _readersToAwait) == 0)
            {
                readersArrived.SetResult();
            }

            await readersArrived.Task.WaitAsync(cancellationToken);
        }

        return ticket;
    }

    public void Insert(SocketTicket ticket) => _tickets[ticket.Id] = ticket;

    public Task<bool> TryRemoveAsync(SocketTicket ticket, CancellationToken cancellationToken = default) =>
        Task.FromResult(_tickets.TryRemove(ticket.Id, out _));

    public Task RemoveExpiredAsync(DateTime utcNow, CancellationToken cancellationToken = default)
    {
        foreach (var ticket in _tickets.Values.Where(item => item.ExpiresOnUtc <= utcNow))
        {
            _tickets.TryRemove(ticket.Id, out _);
        }

        return Task.CompletedTask;
    }

    public Task RemoveAllForUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        foreach (var ticket in _tickets.Values.Where(item => item.UserId == userId))
        {
            _tickets.TryRemove(ticket.Id, out _);
        }

        return Task.CompletedTask;
    }
}

internal sealed class FakeTestimonialRepository : ITestimonialRepository
{
    private readonly List<Testimonial> _testimonials = [];

    public IReadOnlyCollection<Testimonial> Testimonials => _testimonials;

    public Testimonial Add(Guid userId)
    {
        var testimonial = Testimonial.Create(userId, TestData.StartedOnUtc);
        testimonial.Write(5, "Very helpful practice.", true, TestData.StartedOnUtc);
        testimonial.Attribute("Aziza K.", "US", "F-1");
        _testimonials.Add(testimonial);
        return testimonial;
    }

    public Task<Testimonial?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_testimonials.SingleOrDefault(testimonial => testimonial.Id == id));

    public Task<Testimonial?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default) =>
        Task.FromResult(_testimonials.SingleOrDefault(testimonial => testimonial.UserId == userId));

    public void Insert(Testimonial testimonial) => _testimonials.Add(testimonial);

    public void Remove(Testimonial testimonial) => _testimonials.Remove(testimonial);
}
