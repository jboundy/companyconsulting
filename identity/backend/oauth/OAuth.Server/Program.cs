using FastEndpoints;
using Identity.Domain.Models;
using Marten;
using Marten.AspNetIdentity;
using Microsoft.AspNetCore.Identity;
using OAuth.Server.OIDC;
using OpenIddict.Abstractions;
using Wolverine;

namespace OAuth.Server;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Host.UseWolverine(opts =>
        {
            opts.UseRuntimeCompilation();
        });

        builder.Services.AddOpenApi();

        var connString = builder.Configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Missing DefaultConnection connection string.");

        builder.Services.AddMarten(options =>
        {
            options.Connection(connString);

            options.Schema.For<TokenDetail>()
                .Identity(x => x.Id)
                .Duplicate(x => x.ReferenceId, configure: idx =>
                {
                    idx.IsUnique = false;
                })
                .Index(x => x.AuthorizationId)
                .Index(x => x.Subject)
                .Index(x => x.Status);

            options.Schema.For<AuthorizationDetail>()
                .Identity(x => x.Id)
                .Index(x => x.ApplicationId)
                .Index(x => x.Subject)
                .Index(x => x.Status);
        });

        builder.Services.AddIdentity<DomainUser, IdentityRole>(options =>
        {
            options.Password = new PasswordOptions
            {
                RequiredLength = 8
            };
            options.Lockout = new LockoutOptions
            {
                DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10)
            };
        })
        .AddRoles<IdentityRole>()
        .AddMartenStores<DomainUser, IdentityRole>()
        .AddDefaultTokenProviders();

        builder.Services.AddAuthentication()
            .AddGoogle(googleOptions =>
            {
                googleOptions.ClientId = builder.Configuration["Authentication:Google:ClientId"]!;
                googleOptions.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"]!;
                googleOptions.SignInScheme = IdentityConstants.ExternalScheme;
            })
            .AddFacebook(facebookOptions =>
            {
                facebookOptions.AppId = builder.Configuration["Authentication:Facebook:AppId"]!;
                facebookOptions.AppSecret = builder.Configuration["Authentication:Facebook:AppSecret"]!;
                facebookOptions.SignInScheme = IdentityConstants.ExternalScheme;
            });

        builder.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
            {
                policy
                    .WithOrigins("http://localhost:5173") // TODO: fix for prod
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });

        builder.Services.AddOpenIddict()
            .AddCore(options =>
            {
                options.SetDefaultApplicationEntity<AppDetail>()
                       .SetDefaultAuthorizationEntity<AuthorizationDetail>()
                       .SetDefaultScopeEntity<ScopeDetail>()
                       .SetDefaultTokenEntity<TokenDetail>();

                options.Services.AddScoped<IOpenIddictApplicationStore<AppDetail>, AppStore>();
                options.Services.AddScoped<IOpenIddictAuthorizationStore<AuthorizationDetail>, AuthorizationStore>();
                options.Services.AddScoped<IOpenIddictScopeStore<ScopeDetail>, ScopeStore>();
                options.Services.AddScoped<IOpenIddictTokenStore<TokenDetail>, TokenStore>();
            })
            .AddServer(options =>
            {
                options.SetAuthorizationEndpointUris("/connect/authorize")
                       .SetTokenEndpointUris("/connect/token")
                       .SetUserInfoEndpointUris("/connect/userinfo")
                       .SetEndSessionEndpointUris("/connect/logout")
                       .SetRevocationEndpointUris("/connect/revocation");

                options.AllowAuthorizationCodeFlow()
                       .RequireProofKeyForCodeExchange()
                       .AllowRefreshTokenFlow()
                       .AllowClientCredentialsFlow();

                options.UseAspNetCore()
                       .EnableAuthorizationEndpointPassthrough()
                       .EnableTokenEndpointPassthrough()
                       .EnableUserInfoEndpointPassthrough()
                       .EnableEndSessionEndpointPassthrough()
                       .DisableTransportSecurityRequirement(); // TODO: remove for prod

                if (builder.Environment.IsDevelopment())
                {
                    options.AddDevelopmentEncryptionCertificate()
                           .AddDevelopmentSigningCertificate();
                }

                options.RegisterScopes(
                    OpenIddictConstants.Scopes.Profile,
                    OpenIddictConstants.Scopes.Email,
                    OpenIddictConstants.Scopes.Roles,
                    OpenIddictConstants.Scopes.OfflineAccess,
                    "api_scope");
            });

        builder.Services.AddRazorPages();

        builder.Services.ConfigureApplicationCookie(options =>
        {
            options.LoginPath = "/login";
            options.Cookie.SameSite = SameSiteMode.Lax;
        });

        builder.Services.AddAuthorization();

        builder.Services.AddFastEndpoints(options =>
        {
            options.Assemblies = [typeof(Program).Assembly];
        });

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseCors();
        app.UseRouting();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseFastEndpoints();
        app.MapRazorPages();

        app.Run();
    }
}