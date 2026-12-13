// File: backend/OrderMind.Api/Program.cs
// The app's starting point: registers services, then sets up the request pipeline.
using OrderMind.Infrastructure.Inventory;
using OrderMind.Infrastructure.Customers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderMind.Api.Common;
using OrderMind.Core.Common;
using OrderMind.Core.DTOs.Common;
using OrderMind.Infrastructure.Data;
using OrderMind.Infrastructure.Products;

var builder = WebApplication.CreateBuilder(args);

// ---------- Services ----------

// Database (connection string comes from user secrets, never from Git)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddCustomersModule();
builder.Services.AddInventoryModule();
// Which business is calling. TEMPORARY until JWT login exists.
builder.Services.AddScoped<ICurrentUser, DevCurrentUser>();

// Modules (each in its own file)
builder.Services.AddProductsModule();

// Controllers. Bad JSON (e.g. "price": "abc") also returns the project's error format.
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var details = new Dictionary<string, string[]>();
            foreach (var entry in context.ModelState)
            {
                if (entry.Value.Errors.Count > 0)
                    details[entry.Key] = entry.Value.Errors.Select(e => e.ErrorMessage).ToArray();
            }
            return new BadRequestObjectResult(new ErrorResponse("Invalid input.", details));
        };
    });

// Swagger: a web page to try every endpoint
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    // Show the /// comments (summaries, sample requests, responses) from the controllers.
    string xmlFile = Path.Combine(AppContext.BaseDirectory, "OrderMind.Api.xml");
    if (File.Exists(xmlFile))
        options.IncludeXmlComments(xmlFile, includeControllerXmlComments: true);
});

var app = builder.Build();

// ---------- Request pipeline (order matters) ----------

app.UseMiddleware<ErrorHandlingMiddleware>();   // first, so it catches errors from everything after it

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
