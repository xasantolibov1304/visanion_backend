namespace Visanion.Modules.Interviews.Presentation.Testimonials;

using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Domain;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Common.Presentation.Results;
using Visanion.Modules.Interviews.Application.Testimonials.GetMyTestimonial;

internal sealed class GetMyTestimonial : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("interviews/testimonials/me", async (
            [FromServices] ISender sender,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetMyTestimonialQuery(), cancellationToken);

            return result.ToResponse();
        })
        .RequireAuthorization(Policies.User)
        .Produces<Result<MyTestimonialResponse>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces<Result>(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.User);
    }
}
