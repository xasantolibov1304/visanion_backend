namespace Visanion.Common.Tests.Infrastructure.Ai;

using System.Net;
using System.Text;

internal sealed class FakeHttpHandler(params HttpStatusCode[] failuresBeforeSuccess) : HttpMessageHandler
{
    private readonly Queue<HttpStatusCode> _failures = new(failuresBeforeSuccess);

    public string ResponseBody { get; set; } = string.Empty;

    public List<HttpRequestMessage> Requests { get; } = [];

    public List<string> RequestBodies { get; } = [];

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Requests.Add(request);
        RequestBodies.Add(request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken));

        if (_failures.TryDequeue(out var failure))
        {
            return new HttpResponseMessage(failure);
        }

        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(ResponseBody, Encoding.UTF8, "text/event-stream")
        };
    }
}
