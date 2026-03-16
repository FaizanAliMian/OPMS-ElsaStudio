using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace ElsaStudioBlazorWasm.Security;

public class AlwaysAuthenticatedStateProvider : AuthenticationStateProvider
{
    private static readonly ClaimsPrincipal User = new(
        new ClaimsIdentity(
            new[]
            {
                new Claim(ClaimTypes.Name, "demo-user"),
                new Claim(ClaimTypes.Role, "Admin")
            },
            authenticationType: "Demo"
        )
    );

    public override Task<AuthenticationState> GetAuthenticationStateAsync()
        => Task.FromResult(new AuthenticationState(User));
}
