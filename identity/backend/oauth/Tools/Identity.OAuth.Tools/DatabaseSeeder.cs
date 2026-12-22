using Identity.Domain.Models;
using Microsoft.AspNetCore.Identity;
using OpenIddict.Abstractions;

namespace OAuth.Server.Tools
{
    public class DatabaseSeeder
    {
        private readonly IOpenIddictScopeManager _scopeManager;
        private readonly IOpenIddictApplicationManager _appManager;
        private readonly UserManager<DomainUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public DatabaseSeeder(
            IOpenIddictScopeManager scopeManager,
            IOpenIddictApplicationManager appManager,
            UserManager<DomainUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _scopeManager = scopeManager;
            _appManager = appManager;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task SeedAsync(CancellationToken cancellationToken = default)
        {
            await UpsertScopeAsync(new OpenIddictScopeDescriptor
            {
                Name = "api_scope",
                DisplayName = "Access to Backend APIs",
                Resources = { "resource_server_api" }
            }, cancellationToken);

            var spaClients = new[]
            {
                CreateSpaDescriptor(
                    clientId: "web-app",
                    displayName: "Portal Web Application",
                    redirectUris:
                    [
                        "http://localhost:5173/",
                        "http://localhost:5173/signin-oidc",
                        "https://localhost:7023/signin-oidc",
                        "https://oauth.pstmn.io/v1/callback"
                    ],
                    postLogoutRedirectUris:
                    [
                        "http://localhost:5173/",
                        "https://localhost:7023/signout-callback-oidc"
                    ]),
                CreateSpaDescriptor(
                    clientId: "identity-app-ui",
                    displayName: "Identity Web Application",
                    redirectUris:
                    [
                        "http://localhost:5173/",
                        "http://localhost:5173/signin-oidc",
                        "https://localhost:7023/signin-oidc",
                        "https://oauth.pstmn.io/v1/callback"
                    ],
                    postLogoutRedirectUris:
                    [
                        "http://localhost:5173/",
                        "https://localhost:7023/signout-callback-oidc"
                    ])
            };

            foreach (var descriptor in spaClients)
            {
                await UpsertApplicationAsync(descriptor, cancellationToken);
            }

            await UpsertApplicationAsync(new OpenIddictApplicationDescriptor
            {
                ClientId = "admin",
                ClientType = OpenIddictConstants.ClientTypes.Confidential,
                ClientSecret = "admin-super-secret-key-9999",
                DisplayName = "Admin Worker Service",
                Permissions =
                {
                    OpenIddictConstants.Permissions.Endpoints.Token,
                    OpenIddictConstants.Permissions.GrantTypes.ClientCredentials,
                    OpenIddictConstants.Permissions.Prefixes.Scope + "api_scope"
                }
            }, cancellationToken);

            await EnsureAdminUserAsync(cancellationToken);
        }

        private static OpenIddictApplicationDescriptor CreateSpaDescriptor(
            string clientId,
            string displayName,
            IEnumerable<string> redirectUris,
            IEnumerable<string> postLogoutRedirectUris)
        {
            var descriptor = new OpenIddictApplicationDescriptor
            {
                ClientId = clientId,
                ClientType = OpenIddictConstants.ClientTypes.Public,
                DisplayName = displayName,
                Permissions =
                {
                    OpenIddictConstants.Permissions.Endpoints.Authorization,
                    OpenIddictConstants.Permissions.Endpoints.Token,
                    OpenIddictConstants.Permissions.Endpoints.EndSession,
                    OpenIddictConstants.Permissions.GrantTypes.AuthorizationCode,
                    OpenIddictConstants.Permissions.GrantTypes.RefreshToken,
                    OpenIddictConstants.Permissions.ResponseTypes.Code,
                    OpenIddictConstants.Permissions.Scopes.Email,
                    OpenIddictConstants.Permissions.Scopes.Profile,
                    OpenIddictConstants.Permissions.Scopes.Roles,
                    OpenIddictConstants.Permissions.Prefixes.Scope + "api_scope"
                },
                Requirements =
                {
                    OpenIddictConstants.Requirements.Features.ProofKeyForCodeExchange
                }
            };

            foreach (var uri in redirectUris)
            {
                descriptor.RedirectUris.Add(new Uri(uri));
            }

            foreach (var uri in postLogoutRedirectUris)
            {
                descriptor.PostLogoutRedirectUris.Add(new Uri(uri));
            }

            return descriptor;
        }

        private async Task EnsureAdminUserAsync(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            const string adminRole = "Administrator";
            if (!await _roleManager.RoleExistsAsync(adminRole))
            {
                var roleResult = await _roleManager.CreateAsync(new IdentityRole(adminRole));
                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Failed to create role '{adminRole}': {string.Join(", ", roleResult.Errors.Select(e => e.Description))}");
                }
            }

            const string adminEmail = "admin@test.com";
            var adminUser = await _userManager.FindByEmailAsync(adminEmail);

            if (adminUser is null)
            {
                adminUser = new DomainUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var createResult = await _userManager.CreateAsync(adminUser, "P@ssword1!");
                if (!createResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Failed to create admin user '{adminEmail}': {string.Join(", ", createResult.Errors.Select(e => e.Description))}");
                }
            }

            if (!await _userManager.IsInRoleAsync(adminUser, adminRole))
            {
                var roleAssignResult = await _userManager.AddToRoleAsync(adminUser, adminRole);
                if (!roleAssignResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Failed to assign role '{adminRole}' to '{adminEmail}': {string.Join(", ", roleAssignResult.Errors.Select(e => e.Description))}");
                }
            }
        }

        private async Task UpsertScopeAsync(
            OpenIddictScopeDescriptor descriptor,
            CancellationToken cancellationToken)
        {
            var existing = await _scopeManager.FindByNameAsync(descriptor.Name!, cancellationToken);
            if (existing is null)
            {
                await _scopeManager.CreateAsync(descriptor, cancellationToken);
            }
            else
            {
                await _scopeManager.UpdateAsync(existing, descriptor, cancellationToken);
            }
        }

        private async Task UpsertApplicationAsync(
            OpenIddictApplicationDescriptor descriptor,
            CancellationToken cancellationToken)
        {
            var existing = await _appManager.FindByClientIdAsync(descriptor.ClientId!, cancellationToken);
            if (existing is null)
            {
                await _appManager.CreateAsync(descriptor, cancellationToken);
            }
            else
            {
                await _appManager.UpdateAsync(existing, descriptor, cancellationToken);
            }
        }
    }
}