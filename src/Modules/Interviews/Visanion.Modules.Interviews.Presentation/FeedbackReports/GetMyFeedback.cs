namespace Visanion.Modules.Interviews.Presentation.FeedbackReports;

using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Domain;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Common.Presentation.Results;
using Visanion.Modules.Interviews.Application.FeedbackReports.GetMyFeedback;

internal sealed class GetMyFeedback : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("interviews/{id:guid}/feedback", async (
            [FromServices] ISender sender,
            Guid id,
            [FromQuery] Guid? reportId,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetMyFeedbackQuery(id, reportId), cancellationToken);

            return result.ToResponse();
        })
        .RequireAuthorization(Policies.User)
        .Produces<Result<FeedbackReportResponse>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces<Result>(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.User);
    }
}
