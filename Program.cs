using FluentValidation;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using MyWebApi.Exceptions;
using MyWebApi.Mappers;
using MyWebApi.Services;
using MyWebApi.Utils.CustomPipeline;
using Refit;
using Serilog;
using SharpGrip.FluentValidation.AutoValidation.Mvc.Extensions;
using System.Text;
using ProblemDetails = Microsoft.AspNetCore.Mvc.ProblemDetails;

var builder = WebApplication.CreateBuilder(args);

// --- 1. Logging (Serilog) ---
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .CreateLogger();

builder.Host.UseSerilog();

// --- 2. Core Services (Controllers, Cache, Problem Details) ---
builder.Services.AddControllers();
builder.Services.AddMemoryCache();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddOpenApiDocument();

// --- 3. Exception Handlers ---
builder.Services.AddExceptionHandler<NotFoundExceptionHandler>();
builder.Services.AddExceptionHandler<BadRequestExceptionHandler>();
builder.Services.AddExceptionHandler<ForbiddenAccessExceptionHandler>();
builder.Services.AddExceptionHandler<UnauthorizedAccessExceptionHandler>();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// --- 4. Authentication & Authorization ---
const string ISSUER = "Jwt:Issuer";
const string AUDIENCE = "Jwt:Audience";
const string KEY = "Jwt:Key";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = builder.Configuration[ISSUER],
            ValidAudience = builder.Configuration[AUDIENCE],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration[KEY]!)),
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true
        };

        options.Events = new JwtBearerEvents
        {
            OnChallenge = context =>
            {
                context.HandleResponse();
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return context.Response.WriteAsJsonAsync(new ProblemDetails
                {
                    Status = StatusCodes.Status401Unauthorized,
                    Title = "Unauthorized",
                    Detail = "You have to login to access this resource."
                });
            },
            OnForbidden = context =>
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                return context.Response.WriteAsJsonAsync(new ProblemDetails
                {
                    Status = StatusCodes.Status403Forbidden,
                    Title = "Forbidden",
                    Detail = "You do not have permission to access this resource."
                });
            }
        };
    });

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("ProductRead", policy => policy.RequireClaim("permissions", "product-read"))
    .AddPolicy("ProductWrite", policy => policy.RequireClaim("permissions", "product-write"))
    .AddPolicy("OrderRead", policy => policy.RequireClaim("permissions", "order-read"))
    .AddPolicy("OrderWrite", policy => policy.RequireClaim("permissions", "order-write"))
    .AddPolicy("SeniorOnly", policy => policy.RequireClaim("role", "Senior"));

// --- 5. Validation (FluentValidation) ---
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// --- 6. Dependency Injection (Business Services) ---
builder.Services.AddSingleton<ProductMapper>();
builder.Services.AddSingleton<IProductService, ProductServiceImpl>();
builder.Services.AddSingleton<IOrderService, OrderServiceImpl>();
builder.Services.AddHostedService<MyBackgroundWorker>();

// --- 7. External API (Refit) ---
builder.Services.AddRefitClient<IRecipeApiService>()
    .ConfigureHttpClient(c =>
    {
        c.BaseAddress = new Uri(builder.Configuration["RecipeApi:BaseUrl"]!);
    });

// --- 8. Health Checks ---
builder.Services.AddHealthChecks();
builder.Services.AddHealthChecksUI(setup =>
{
    setup.AddHealthCheckEndpoint("Basic Health Check", "/health");
    setup.SetEvaluationTimeInSeconds(60);
}).AddInMemoryStorage();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseOpenApi();
    app.UseSwaggerUi();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// app.UseMiddleware<ApiKeyMiddleware>();

app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});
app.MapHealthChecksUI();
app.MapControllers();

app.Run();