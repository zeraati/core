using FastEndpoints;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Routing;

namespace Common.Auth;

public class AuthService(IHttpClientFactory clients) : IScoped
{
    public async Task SyncPermissions(Uri endpoint, string apiKey, EndpointDataSource dataSource, CancellationToken cancellation)
    {
        var permissions = GetPermissions(dataSource);

        using var client = clients.CreateClient();

        var body = new { permissions };
        var content = JsonContent.Create(body);
        using var request = new HttpRequestMessage(HttpMethod.Post, endpoint){Content = content};
        //request.Headers.Add(Authentication.ApiKeyHeader, apiKey);

        using var response = await client.SendAsync(request, cancellation);
        response.EnsureSuccessStatusCode();
    }

    public static string[] GetPermissions(EndpointDataSource dataSource)
    {
        var endpoints = dataSource.Endpoints.Select(x => x.Metadata.GetMetadata<EndpointDefinition>()).OfType<EndpointDefinition>();
        var endpointsWithPermissions = endpoints.Where(x => x.AllowedPermissions?.Count > 0);
        var permissions = endpointsWithPermissions.SelectMany(x => x.AllowedPermissions!).OrderBy(x => x).ToArray();
        return permissions;
    }
}
