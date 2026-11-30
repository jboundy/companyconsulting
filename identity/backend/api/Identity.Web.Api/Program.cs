
using FastEndpoints;
using FastEndpoints.Swagger;
using JasperFx;
using Marten;
using Wolverine;
using Wolverine.Marten;

namespace Identity.Web.Api;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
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

        builder.Services.AddAuthorization().AddFastEndpoints().SwaggerDocument(o =>

                o.DocumentSettings = s =>
                {
                    s.DocumentName = "v1";
                    s.Title = "Identity API";
                    s.Version = "v1";
                }
            );
        var app = builder.Build();
        if (app.Environment.IsDevelopment())
        {
            app.UseSwaggerGen();
        }

        app.UseAuthorization()
            .UseFastEndpoints(c => c.Errors.UseProblemDetails());
        app.UseHttpsRedirection();
        app.Run();
    }
}
