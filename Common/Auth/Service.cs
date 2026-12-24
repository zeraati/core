using System.Net.Http.Json;
using FastEndpoints;
using Microsoft.AspNetCore.Routing;

namespace Common.Auth;

public class AuthService(IHttpClientFactory clients) : IScoped
{
    internal const string SyncClientName = "AuthPermissionSync";

    public async Task SyncPermissionsAsync(Uri endpoint, string applicationName, string apiKey,
        EndpointDataSource dataSource, CancellationToken cancellation)
    {
        ArgumentNullException.ThrowIfNull(endpoint);
        ArgumentException.ThrowIfNullOrWhiteSpace(apiKey);
        if (!endpoint.IsAbsoluteUri || endpoint.Scheme != Uri.UriSchemeHttps)
            throw new ArgumentException("The permission sync endpoint must use HTTPS.", nameof(endpoint));

        var permissions = GetPermissions(dataSource, applicationName);

        using var client = clients.CreateClient(SyncClientName);
        foreach (var batch in permissions.Chunk(500))
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, endpoint)
            {
                Content = JsonContent.Create(new { permissions = batch })
            };
            request.Headers.Add(Authentication.ApiKeyHeader, apiKey);
            using var response = await client.SendAsync(request, cancellation);
            response.EnsureSuccessStatusCode();
        }
    }

    public static string[] GetPermissions(EndpointDataSource dataSource, string applicationName)
    {
        var prefix = applicationName + ".";
        return dataSource.Endpoints.Select(x => x.Metadata.GetMetadata<EndpointDefinition>())
            .Where(x => x?.AllowedPermissions?.Count > 0).SelectMany(x => x!.AllowedPermissions!)
            .Select(x => x.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) ? x[prefix.Length..] : x)
            .Distinct().OrderBy(x => x).ToArray();
    }
}
