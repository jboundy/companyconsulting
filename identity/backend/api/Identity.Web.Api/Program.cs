
using FastEndpoints;
using FastEndpoints.Swagger;
using Identity.Domain.Models;
using Identity.Web.Api.Configuration;
using JasperFx;
using Marten;
using Marten.AspNetIdentity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Wolverine;
using Wolverine.Marten;

namespace Identity.Web.Api;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>()!;
        builder.Services.AddSingleton(jwtSettings);
        var connString = builder.Configuration.GetConnectionString("DefaultConnection")!;

        builder.Host.UseWolverine().StartAsync();
        builder.Services.AddMarten(opts =>
        {
            opts.Connection(connString);
            opts.DatabaseSchemaName = "db";
            opts.UseSystemTextJsonForSerialization();
            opts.CreateDatabasesForTenants(c =>
            {
                c.MaintenanceDatabase(connString);
                c.ForTenant()
                    .CheckAgainstPgDatabase()
                    .WithOwner("postgres")
                    .WithEncoding("UTF-8")
                    .ConnectionLimit(-1);
            });

            if (builder.Environment.IsDevelopment())
            {
                opts.AutoCreateSchemaObjects = AutoCreate.All;
            }
        }).IntegrateWithWolverine();

        builder.Services.AddIdentity<DomainUser, IdentityRole>(options =>
                {
                    // Configure password/user requirements if needed
                    options.Password = new PasswordOptions
                    {
                        RequiredLength = 8
                    };
                    options.Lockout = new LockoutOptions
                    {
                        DefaultLockoutTimeSpan = new TimeSpan(0, 10, 0)
                    };
                })
                .AddRoles<IdentityRole>()
                .AddMartenStores<DomainUser, IdentityRole>()
                .AddDefaultTokenProviders();

        builder.Services.AddAuthorization().AddFastEndpoints().SwaggerDocument(o =>

                o.DocumentSettings = s =>
                {
                    s.DocumentName = "v1";
                    s.Title = "Identity API";
                    s.Version = "v1";
                }
            );

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.Authority = jwtSettings.Authority;
            options.RequireHttpsMetadata = builder.Environment.IsProduction();

            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtSettings.Issuer,
                ValidateAudience = true,
                ValidAudience = jwtSettings.Audience,
                ValidateLifetime = true,
                NameClaimType = "name",
                RoleClaimType = "role"
            };
        });

        const string corsPolicyName = "FrontendCors";

        var allowedOrigins = builder.Configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>() ?? ["http://localhost:5173/"];

        builder.Services.AddCors(options =>
        {
            options.AddPolicy(corsPolicyName, policy =>
            {
                policy.WithOrigins(allowedOrigins)
                      .AllowAnyHeader()
                      .AllowAnyMethod()
                      .AllowCredentials();
            });
        });

        var app = builder.Build();
        if (app.Environment.IsDevelopment())
        {
            app.UseSwaggerGen();
        }
        app.UseCors(corsPolicyName);
        app.UseAuthorization()
            .UseFastEndpoints(c => c.Errors.UseProblemDetails());
        app.UseHttpsRedirection();
        app.Run();
    }
}
