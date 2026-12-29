using System.Security.Claims;
using FastEndpoints;
using Identity.Domain.Models;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;

namespace OAuth.Server.Features.OAuth.Token
{
    public class Endpoint(UserManager<DomainUser> userManager) : EndpointWithoutRequest
    {
        public override void Configure()
        {
            Post("/connect/token");
            AllowAnonymous();
        }

        public override async Task HandleAsync(CancellationToken ct)
        {
            var request = HttpContext.GetOpenIddictServerRequest()
                ?? throw new InvalidOperationException("The OpenID Connect request cannot be retrieved.");

            if (request.IsAuthorizationCodeGrantType())
            {
                var result = await HttpContext.AuthenticateAsync(
                    OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);

                var userId = result.Principal?.GetClaim(OpenIddictConstants.Claims.Subject);
                if (!result.Succeeded || string.IsNullOrWhiteSpace(userId))
                {
                    await Send.ResultAsync(Results.Forbid(
                        authenticationSchemes: [OpenIddictServerAspNetCoreDefaults.AuthenticationScheme],
                        properties: new AuthenticationProperties(new Dictionary<string, string?>
                        {
                            [OpenIddictServerAspNetCoreConstants.Properties.Error] = OpenIddictConstants.Errors.InvalidGrant,
                            [OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] = "The token is no longer valid."
                        })));
                    return;
                }

                var user = await userManager.FindByIdAsync(userId);
                if (user is null)
                {
                    await Send.ResultAsync(Results.Forbid(
                        authenticationSchemes: [OpenIddictServerAspNetCoreDefaults.AuthenticationScheme],
                        properties: new AuthenticationProperties(new Dictionary<string, string?>
                        {
                            [OpenIddictServerAspNetCoreConstants.Properties.Error] = OpenIddictConstants.Errors.InvalidGrant,
                            [OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] = "The user account no longer exists."
                        })));
                    return;
                }

                var identity = new ClaimsIdentity(
                    authenticationType: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
                    nameType: OpenIddictConstants.Claims.Name,
                    roleType: OpenIddictConstants.Claims.Role);

                identity.SetClaim(OpenIddictConstants.Claims.Subject, user.Id);
                identity.SetClaim(OpenIddictConstants.Claims.Email, user.Email ?? string.Empty);
                identity.SetScopes(request.GetScopes());
                identity.SetDestinations(static claim => claim.Type switch
                {
                    OpenIddictConstants.Claims.Subject =>
                        [OpenIddictConstants.Destinations.AccessToken, OpenIddictConstants.Destinations.IdentityToken],
                    OpenIddictConstants.Claims.Email when claim.Subject!.HasScope(OpenIddictConstants.Scopes.Email) =>
                        [OpenIddictConstants.Destinations.AccessToken, OpenIddictConstants.Destinations.IdentityToken],
                    _ => [OpenIddictConstants.Destinations.AccessToken]
                });

                await Send.ResultAsync(Results.SignIn(
                    new ClaimsPrincipal(identity),
                    authenticationScheme: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme));
                return;
            }

            if (request.IsClientCredentialsGrantType())
            {
                var identity = new ClaimsIdentity(
                    authenticationType: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
                    nameType: OpenIddictConstants.Claims.Name,
                    roleType: OpenIddictConstants.Claims.Role);

                identity.SetClaim(OpenIddictConstants.Claims.Subject, request.ClientId ?? string.Empty);
                identity.SetScopes(request.GetScopes());
                identity.SetDestinations(static _ => [OpenIddictConstants.Destinations.AccessToken]);

                await Send.ResultAsync(Results.SignIn(
                    new ClaimsPrincipal(identity),
                    authenticationScheme: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme));
                return;
            }

            throw new InvalidOperationException("The specified grant type is not supported.");
        }
    }
}