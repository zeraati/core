using Common.HttpClient;
using FastEndpoints;
using Microsoft.AspNetCore.Routing;

namespace Common.Auth;

public class AuthService(HttpClientService clientService) : IScoped
{
    public async Task SyncPermissions(string authUrl, string apikey, EndpointDataSource dataSource, CancellationToken cancellation)
    {
        var request = new HttpClientRequest(HttpMethod.Post, authUrl +"api/permission");
        request.Body=new { Permissions = GetPermissions(dataSource) };
        request.ApiKey = apikey;
        request.AuthUrl = authUrl;
        var a=await clientService.Send<object>(request, cancellation);
    }

    public static string[] GetPermissions(EndpointDataSource dataSource)
    {
        var endpoints = dataSource.Endpoints.Select(x => x.Metadata.GetMetadata<EndpointDefinition>()).OfType<EndpointDefinition>();
        var endpointsWithPermissions = endpoints.Where(x => x.AllowedPermissions?.Count > 0);
        var permissions = endpointsWithPermissions.SelectMany(x =>x.AllowedPermissions!).OrderBy(x => x).ToArray();
        return permissions;
    }
}
