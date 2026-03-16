using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace ElsaStudioBlazorWasm.Security;

public class NoAuthAuthenticationStateProvider : AuthenticationStateProvider
{
    private static readonly AuthenticationState Anonymous =
        new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));

    public override Task<AuthenticationState> GetAuthenticationStateAsync()
        => Task.FromResult(Anonymous);
}
