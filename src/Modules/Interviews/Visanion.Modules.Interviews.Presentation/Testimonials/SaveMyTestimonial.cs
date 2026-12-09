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
using Visanion.Modules.Interviews.Application.Testimonials.SaveMyTestimonial;
using Visanion.Modules.Interviews.Presentation.Testimonials.Requests;

internal sealed class SaveMyTestimonial : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("interviews/testimonials/me", async (
            [FromServices] ISender sender,
            [FromBody] SaveMyTestimonialRequest request,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(
                new SaveMyTestimonialCommand(request.Rating, request.Text, request.ShowPublicly),
                cancellationToken);

            return result.ToResponse();
        })
        .RequireAuthorization(Policies.User)
        .Produces<Result>(StatusCodes.Status200OK)
        .Produces<Result>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces<Result>(StatusCodes.Status404NotFound)
        .Produces<Result>(StatusCodes.Status409Conflict)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.User);
    }
}
