using System.Security.Claims;
using System.Web;
using FastEndpoints;
using Identity.Domain.Models;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Identity;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;

namespace OAuth.Server.Features.OAuth.Authorize
{
    public class Endpoint : EndpointWithoutRequest
    {
        private readonly UserManager<DomainUser> _userManager;

        public Endpoint(UserManager<DomainUser> userManager)
        {
            _userManager = userManager;
        }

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

            identity.AddClaim(OpenIddictConstants.Claims.Subject, user.Id);
            identity.AddClaim(OpenIddictConstants.Claims.Email, user.Email ?? string.Empty);
            identity.AddClaim(OpenIddictConstants.Claims.Name, user.UserName ?? string.Empty);

            identity.SetDestinations(claim => claim.Type switch
            {
                OpenIddictConstants.Claims.Subject or
                OpenIddictConstants.Claims.Name or
                OpenIddictConstants.Claims.Email
                    => [OpenIddictConstants.Destinations.AccessToken, OpenIddictConstants.Destinations.IdentityToken],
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