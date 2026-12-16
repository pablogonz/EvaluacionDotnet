using System.Net;
using System.Text;

namespace UserApi.Tests.Helpers;

internal sealed class FakeHttpMessageHandler(HttpStatusCode statusCode, string jsonContent) : HttpMessageHandler
{
    public HttpRequestMessage? LastRequest { get; private set; }
    public int CallCount { get; private set; }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        LastRequest = request;
        CallCount++;

        return Task.FromResult(new HttpResponseMessage(statusCode)
        {
            Content = new StringContent(jsonContent, Encoding.UTF8, "application/json")
        });
    }
}
