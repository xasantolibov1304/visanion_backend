namespace Visanion.Modules.Billing.Presentation.UsageLimits;

using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Domain;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Common.Presentation.Results;
using Visanion.Modules.Billing.Application.UsageLimits.UpdateUsageLimits;
using Visanion.Modules.Billing.Presentation.UsageLimits.Requests;

internal sealed class UpdateUsageLimits : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("admin/billing/limits", async (
            [FromServices] ISender sender,
            [FromBody] UpdateUsageLimitsRequest request,
            CancellationToken cancellationToken) =>
        {
            var command = new UpdateUsageLimitsCommand(
                request.TrialInterviews,
                request.TrialDocumentUploads,
                request.TrialDocumentChecks,
                request.DocumentUploadsPerDay,
                request.DocumentChecksPerDay,
                request.TrialFeedbackDiscussionsPerInterview,
                request.TrialFeedbackDiscussionMinutes);

            var result = await sender.Send(command, cancellationToken);

            return result.ToResponse();
        })
        .RequireAuthorization(Policies.Admin)
        .Produces<Result>(StatusCodes.Status200OK)
        .Produces<Result>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.Admin);
    }
}
