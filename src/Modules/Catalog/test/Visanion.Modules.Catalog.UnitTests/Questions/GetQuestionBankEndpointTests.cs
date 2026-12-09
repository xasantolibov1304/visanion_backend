namespace Visanion.Modules.Catalog.UnitTests.Questions;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Routing;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Application.Questions;
using Visanion.Modules.Catalog.Presentation.Questions;

public class GetQuestionBankEndpointTests
{
    [Fact]
    public void Map_RequiresASignedInUser()
    {
        var endpoint = MapEndpoint();

        var policies = endpoint.Metadata.GetOrderedMetadata<IAuthorizeData>().Select(data => data.Policy);
        Assert.Equal([Policies.User], policies);
        Assert.Null(endpoint.Metadata.GetMetadata<IAllowAnonymous>());
    }

    [Fact]
    public void Map_DescribesTheResponsesForOpenApi()
    {
        var responses = MapEndpoint().Metadata.GetOrderedMetadata<IProducesResponseTypeMetadata>();

        Assert.Contains(responses, response =>
            response.StatusCode == StatusCodes.Status200OK &&
            response.Type == typeof(Result<IReadOnlyList<VisaTypeQuestionResponse>>));
        Assert.Contains(responses, response => response.StatusCode == StatusCodes.Status401Unauthorized);
        Assert.Contains(responses, response =>
            response.StatusCode == StatusCodes.Status404NotFound && response.Type == typeof(Result));
    }

    private static RouteEndpoint MapEndpoint()
    {
        var app = WebApplication.CreateSlimBuilder().Build();

        new GetQuestionBank().MapEndpoint(app);

        return Assert.Single(((IEndpointRouteBuilder)app).DataSources.SelectMany(source => source.Endpoints).OfType<RouteEndpoint>());
    }
}
