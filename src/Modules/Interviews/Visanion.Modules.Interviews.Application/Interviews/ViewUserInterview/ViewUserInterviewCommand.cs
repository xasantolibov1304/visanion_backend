namespace Visanion.Modules.Interviews.Application.Interviews.ViewUserInterview;

using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Auditing;
using Visanion.Modules.Interviews.Application.Abstractions.Data;
using Visanion.Modules.Interviews.Application.Interviews.GetMyInterview;
using Visanion.Modules.Interviews.Domain.Interviews;

public sealed record ViewUserInterviewCommand(Guid InterviewId) : ICommand<InterviewResponse>;

internal sealed class ViewUserInterviewCommandHandler(
    IUnitOfWork unitOfWork,
    IInterviewRepository repository,
    IAuditLog auditLog,
    IDbConnectionFactory dbConnectionFactory) : ICommandHandler<ViewUserInterviewCommand, InterviewResponse>
{
    public async Task<Result<InterviewResponse>> Handle(ViewUserInterviewCommand request, CancellationToken cancellationToken)
    {
        var interview = await repository.GetAsync(request.InterviewId, cancellationToken);
        if (interview is null)
        {
            return Result.Failure<InterviewResponse>(InterviewErrors.NotFound);
        }

        auditLog.RecordView(interview.UserId, AuditedResources.Interview, interview.Id);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var response = await InterviewReader.ReadOwnedAsync(connection, interview.Id, interview.UserId, cancellationToken);

        return response is null
            ? Result.Failure<InterviewResponse>(InterviewErrors.NotFound)
            : response;
    }
}
