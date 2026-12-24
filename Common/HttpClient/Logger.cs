using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace Common.HttpClient;

public partial class HttpClientService
{
    private void LogRequest(HttpRequestMessage request, string? bodyJson)
    {
        var headers = client.DefaultRequestHeaders
            .Concat(request.Headers)
            .Concat(request.Content?.Headers ?? Enumerable.Empty<KeyValuePair<string, IEnumerable<string>>>())
            .Select(x => $"{x.Key}: {string.Join(", ", x.Value)}").ToArray();

        var requestLog = new { Type = "HTTP request", Method = request.Method.Method, Url = request.RequestUri?.ToString(), Headers = headers, Body = bodyJson };
        logger.LogInfo(requestLog);
    }

    private void LogResponse(HttpRequestMessage request, HttpResponseMessage response, string? responseContent, Stopwatch watch)
    {
        watch.Stop();
        var headers = response.Headers.Select(x => $"{x.Key}: {string.Join(", ", x.Value)}").ToArray();
        var responseLog = new { Type = "HTTP response", RequestUrl = request.RequestUri?.ToString(), ResponseUrl = response.RequestMessage?.RequestUri?.ToString(), StatusCode = (int)response.StatusCode, response.ReasonPhrase, Headers = headers, Body = responseContent, DurationMs = watch.ElapsedMilliseconds };
        logger.LogInfo(responseLog);
    }
}




