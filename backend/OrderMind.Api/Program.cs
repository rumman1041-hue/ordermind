using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderMind.Api.Extensions;
using OrderMind.Api.Middleware;
using OrderMind.Core.Dtos;
using OrderMind.Core.Settings;
using OrderMind.Infrastructure;
using OrderMind.Infrastructure.Auth;
using OrderMind.Infrastructure.Data;
using OrderMind.Infrastructure.Reports;
using OrderMind.Infrastructure.Routes;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        // Validation errors (missing field, bad email, short password...) -> 400 in the shared error format.
        options.InvalidModelStateResponseFactory = context =>
        {
            var details = context.ModelState
                .Where(entry => entry.Value is { Errors.Count: > 0 })
                .ToDictionary(
                    entry => entry.Key,
                    entry => entry.Value!.Errors
                        .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage) ? "Invalid value." : e.ErrorMessage)
                        .ToArray());

            return new BadRequestObjectResult(new ErrorResponse { Error = "Validation failed.", Details = details });
        };
    });
builder.Services.AddSwaggerWithJwt();
builder.Services.Configure<ReportSettings>(builder.Configuration.GetSection(ReportSettings.SectionName));

// One line per module. Each teammate adds their own AddXxxModule() here (one line each, so merges stay easy).
builder.Services.AddInfrastructureModule(builder.Configuration);
builder.Services.AddAuthModule(builder.Configuration);   // JWT bearer authentication
builder.Services.AddAccountModule();                      // Rumman: register/login/me + staff
builder.Services.AddReportsModule();                      // Rumman: dashboard reports
builder.Services.AddRoutesModule();                       // Rumman: areas graph + delivery route
// builder.Services.AddProductsModule();                  // Mehreen
// builder.Services.AddOrdersModule();                    // Abeera
// builder.Services.AddAiModule();                        // Momina

var app = builder.Build();

// First in the pipeline so it can catch errors from everything below it.
app.UseMiddleware<ErrorHandlingMiddleware>();

// On the cloud test server we set Database__MigrateOnStartup=true so each deploy updates the database itself.
if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
{
    using var migrateScope = app.Services.CreateScope();
    await migrateScope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
}

// Swagger stays on for the shared test server too (the team uses it as the API contract).
app.UseSwagger();
app.UseSwaggerUI();

if (app.Environment.IsDevelopment())
{
    // Fill the local database with demo data. Does nothing if it is already there.
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var demoPassword = app.Configuration["Seed:DemoPassword"] ?? "Demo@12345";
    await DbSeeder.SeedAsync(db, demoPassword);
}

// Order matters: authentication (who are you) before authorization (what may you do).
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

// Needed so the test project can start the app later (integration tests).
public partial class Program { }
