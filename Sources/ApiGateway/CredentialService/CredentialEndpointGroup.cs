using ApiGateway.CredentialService.Endpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace ApiGateway.CredentialService;

public static class CredentialEndpointGroup
{
    public static void MapCredentialEndpointGroup(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapLoginEndpoint();
        endpoints.MapRegisterEndpoint();

        var verificationGroup = endpoints.MapGroup("/verification");
        verificationGroup.MapEmailVerificationEndpoint();
        verificationGroup.MapRequestVerificationActionEndpoint();
    }
}
