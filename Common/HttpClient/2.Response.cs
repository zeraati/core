using System.Net;
using System.Text.Json;
using Common.Extension;

namespace Common.HttpClient;

public class HttpClientResponse
{
    public HttpClientResponse() { }

    public virtual async Task Set(HttpResponseMessage response, CancellationToken cancellation)
    {
        IsSuccess = response.IsSuccessStatusCode;
        StatusCode = response.StatusCode;
        ReasonPhrase = response.ReasonPhrase;
        ResponseContent = await response.Content.ReadAsStringAsync(cancellation);
    }

    public string ResponseContent { get; set; } = null!;
    public bool IsSuccess { get; set; }
    public HttpStatusCode? StatusCode { get; private set; }
    public string? ReasonPhrase { get; private set; }
    public long DurationMs { get; set; }
}

public class HttpClientResponse<TResponse> : HttpClientResponse
{
    public override async Task Set(HttpResponseMessage response, CancellationToken cancellation)
    {
        await base.Set(response, cancellation);
        if (IsSuccess == false || ResponseContent.Empty()) return;

        try { Response = Json.Deserialize<TResponse>(ResponseContent); }
        catch (JsonException exception) { ResponseContent = $"Deserialization failed: {exception.Message}, ResponseContent: {ResponseContent}"; }
    }

    public TResponse? Response { get; private set; }

}


