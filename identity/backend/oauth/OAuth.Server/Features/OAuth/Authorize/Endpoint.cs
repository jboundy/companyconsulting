using System.Security.Claims;
using System.Web;
using FastEndpoints;
using Identity.Domain.Models;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;

namespace OAuth.Server.Features.OAuth.Authorize
{
    public class Endpoint(UserManager<DomainUser> userManager, IOpenIddictScopeManager scopeManager) : EndpointWithoutRequest
    {
        private readonly UserManager<DomainUser> _userManager = userManager;
        private readonly IOpenIddictScopeManager _scopeManager = scopeManager;

        public override void Configure()
        {
            Verbs(Http.GET, Http.POST);
            Routes("/connect/authorize");
            AllowAnonymous();
        }

        public override async Task HandleAsync(CancellationToken ct)
        {
            var request = HttpContext.GetOpenIddictServerRequest()
                ?? throw new InvalidOperationException("The OpenID Connect request cannot be retrieved.");
            var returnUrl = HttpContext.Request.PathBase +
                        HttpContext.Request.Path +
                        HttpContext.Request.QueryString;
            var result = await HttpContext.AuthenticateAsync(IdentityConstants.ApplicationScheme);
            if (!result.Succeeded || result.Principal == null)
            {
                await Send.RedirectAsync($"/login?returnUrl={HttpUtility.UrlEncode(returnUrl)}");
                return;
            }

            var user = await _userManager.GetUserAsync(result.Principal);
            if (user == null)
            {
                await Send.RedirectAsync($"/login?returnUrl={HttpUtility.UrlEncode(returnUrl)}");
                return;
            }

            // 4. Create the identity & claims to embed into the issued Authorization Code
            var identity = new ClaimsIdentity(
                authenticationType: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
                nameType: OpenIddictConstants.Claims.Name,
                roleType: OpenIddictConstants.Claims.Role);

            identity.SetClaim(OpenIddictConstants.Claims.Subject, user.Id);
            identity.SetClaim(OpenIddictConstants.Claims.Email, user.Email ?? string.Empty);
            identity.SetClaim(OpenIddictConstants.Claims.Name, user.UserName ?? string.Empty);

            identity.SetScopes(request.GetScopes());
            identity.SetResources(await _scopeManager.ListResourcesAsync(identity.GetScopes(), ct).ToListAsync(ct));

            identity.SetDestinations(static claim => claim.Type switch
            {
                OpenIddictConstants.Claims.Subject =>
                    [OpenIddictConstants.Destinations.AccessToken, OpenIddictConstants.Destinations.IdentityToken],
                OpenIddictConstants.Claims.Email or OpenIddictConstants.Claims.Name
                    when claim.Subject!.HasScope(OpenIddictConstants.Scopes.Email) || claim.Subject!.HasScope(OpenIddictConstants.Scopes.Profile) =>
                    [OpenIddictConstants.Destinations.AccessToken, OpenIddictConstants.Destinations.IdentityToken],
                _ => [OpenIddictConstants.Destinations.AccessToken]
            });

            identity.SetScopes(request.GetScopes());
            var claimsPrincipal = new ClaimsPrincipal(identity);
            await Send.ResultAsync(Results.SignIn(
                claimsPrincipal,
                properties: null,
                authenticationScheme: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme));
        }
    }
}