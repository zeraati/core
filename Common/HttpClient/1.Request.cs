using Common.Extension;
using System.Net.Http.Headers;
using System.Text;

namespace Common.HttpClient;

public class HttpClientRequest
{
    public HttpClientRequest(HttpMethod method, string url) { Method = method; Url = url; }

    public HttpMethod Method { get; private set; }
    public string Url { get; private set; }
    public object? Body { get; set; }
    public string? Token { get; set; }
    public string? ApiKey { get; set; }
    public string? AuthUrl { get; set; }
}

public partial class HttpClientService
{
    private async Task<(HttpRequestMessage Request, string? BodyJson)> CreateRequest(HttpClientRequest clientRequest, CancellationToken cancellation)
    {
        // url
        if (Uri.TryCreate(clientRequest.Url, UriKind.Absolute, out var absoluteUri) == false) throw new ArgumentException("Invalid URL");
        var request = new HttpRequestMessage(clientRequest.Method, absoluteUri);

        // body
        var bodyJson = clientRequest.Body switch
        {
            null => null,
            string json => json,
            _ => Json.Serialize(clientRequest.Body)
        };
        if (bodyJson is not null) request.Content = new StringContent(bodyJson, Encoding.UTF8, "application/json");

        // token
        var token = clientRequest.Token;
        if (clientRequest.ApiKey.Empty() == false)
        {
            if (clientRequest.AuthUrl == null) throw new ArgumentNullException(nameof(clientRequest.AuthUrl));
            token = await GetAppToken(clientRequest.AuthUrl, clientRequest.ApiKey!, cancellation);
        }
        if (token != null) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        return (request, bodyJson);
    }
}