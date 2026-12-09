namespace Visanion.Modules.Catalog.UnitTests.SuccessStories;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Routing;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Common.Presentation.RateLimiting;
using Visanion.Modules.Catalog.Presentation.SuccessStories;

public class SuccessStoryEndpointTests
{
    public static TheoryData<IEndpoint> AdminEndpoints =>
    [
        new GetAllSuccessStories(),
        new GetSuccessStory(),
        new CreateSuccessStory(),
        new UpdateSuccessStory(),
        new DeleteSuccessStory(),
        new UploadSuccessStoryImage(),
        new RemoveSuccessStoryImage()
    ];

    [Fact]
    public void PublicList_IsOpenToVisitorsAndRateLimited()
    {
        var endpoint = Map(new GetSuccessStories());

        Assert.Empty(endpoint.Metadata.GetOrderedMetadata<IAuthorizeData>());
        Assert.Equal(RateLimitPolicies.Public, endpoint.Metadata.GetMetadata<EnableRateLimitingAttribute>()?.PolicyName);
    }

    [Theory]
    [MemberData(nameof(AdminEndpoints))]
    public void AdminEndpoint_RequiresAnAdmin(IEndpoint adminEndpoint)
    {
        var endpoint = Map(adminEndpoint);

        Assert.StartsWith("admin/catalog/success-stories", endpoint.RoutePattern.RawText);
        Assert.Equal([Policies.Admin], endpoint.Metadata.GetOrderedMetadata<IAuthorizeData>().Select(data => data.Policy));
    }

    private static RouteEndpoint Map(IEndpoint endpoint)
    {
        var app = WebApplication.CreateSlimBuilder().Build();

        endpoint.MapEndpoint(app);

        return Assert.Single(((IEndpointRouteBuilder)app).DataSources.SelectMany(source => source.Endpoints).OfType<RouteEndpoint>());
    }
}
