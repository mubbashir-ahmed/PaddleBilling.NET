using System.Net;
using System.Net.Http.Headers;
using System.Text;

namespace PaddleBilling.NET.Tests.TestHelpers;

/// <summary>
/// Queues canned HTTP responses and records the requests it receives.
/// </summary>
internal sealed class StubHttpMessageHandler : HttpMessageHandler
{
    private readonly Queue<Func<HttpRequestMessage, HttpResponseMessage>> _responses = new();

    public List<HttpRequestMessage> Requests { get; } = new();

    public List<string?> RequestBodies { get; } = new();

    public StubHttpMessageHandler EnqueueJson(HttpStatusCode statusCode, string json)
        => Enqueue(statusCode, json, "application/json");

    public StubHttpMessageHandler Enqueue(HttpStatusCode statusCode, string body, string mediaType = "application/json")
    {
        _responses.Enqueue(_ =>
        {
            var content = new ByteArrayContent(Encoding.UTF8.GetBytes(body ?? string.Empty));
            content.Headers.ContentType = new MediaTypeHeaderValue(mediaType);
            return new HttpResponseMessage(statusCode) { Content = content };
        });
        return this;
    }

    public StubHttpMessageHandler Enqueue(Func<HttpRequestMessage, HttpResponseMessage> response)
    {
        _responses.Enqueue(response);
        return this;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Requests.Add(request);

        if (request.Content is not null)
        {
#if NET10_0_OR_GREATER
            RequestBodies.Add(await request.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false));
#else
            RequestBodies.Add(await request.Content.ReadAsStringAsync().ConfigureAwait(false));
#endif
        }
        else
        {
            RequestBodies.Add(null);
        }

        if (_responses.Count == 0)
        {
            throw new InvalidOperationException("No queued responses left for StubHttpMessageHandler.");
        }

        return _responses.Dequeue()(request);
    }
}
