namespace Visanion.Modules.Billing.Presentation.Packages;

using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Domain;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Common.Presentation.Results;
using Visanion.Modules.Billing.Application.Packages.CreatePackage;
using Visanion.Modules.Billing.Presentation.Packages.Requests;

internal sealed class CreatePackage : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("admin/billing/packages", async (
            [FromServices] ISender sender,
            [FromBody] CreatePackageRequest request,
            CancellationToken cancellationToken) =>
        {
            var command = new CreatePackageCommand
            {
                Code = request.Code,
                Kind = request.Kind,
                PriceAmount = request.PriceAmount,
                Currency = request.Currency,
                InterviewCredits = request.InterviewCredits,
                DailyInterviewLimit = request.DailyInterviewLimit,
                FeedbackDiscussionsPerInterview = request.FeedbackDiscussionsPerInterview,
                FeedbackDiscussionMinutes = request.FeedbackDiscussionMinutes,
                ValidityDays = request.ValidityDays,
                SortOrder = request.SortOrder,
                Names = request.Names
            };

            var result = await sender.Send(command, cancellationToken);

            return result.ToResponse();
        })
        .RequireAuthorization(Policies.Admin)
        .Produces<Result<Guid>>(StatusCodes.Status200OK)
        .Produces<Result>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<Result>(StatusCodes.Status409Conflict)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.Admin);
    }
}
