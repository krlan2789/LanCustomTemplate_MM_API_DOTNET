using ApiGateway.UserService.Endpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace ApiGateway.UserService;

public static class UserEndpointGroup
{
    public static void MapUserEndpointGroup(this IEndpointRouteBuilder endpoints)
    {
        var userGroup = endpoints.MapGroup("/user");

        userGroup.MapRetrieveAccountEndpoint();
        userGroup.MapManageAccountEndpoint();
    }
}
