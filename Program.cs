using FluentValidation;
using SharpGrip.FluentValidation.AutoValidation.Endpoints.Extensions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using MyWebApi.Services;
using MyWebApi.Utils.CustomPipeline;
using MyWebApi.Utils.CustomValidtors;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

const string ISSUER = "Jwt:Issuer";
const string AUDIENCE = "Jwt:Audience";
const string KEY = "Jwt:Key";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new()
        {
            // Provide valid fields
            ValidIssuer = builder.Configuration[ISSUER],
            ValidAudience = builder.Configuration[AUDIENCE],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration[KEY]!)),
            // What we want to validate
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true
        };
    });

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("ProductRead", policy => policy.RequireClaim("permissions", "product-read"))
    .AddPolicy("ProductWrite", policy => policy.RequireClaim("permissions", "product-write"))
    .AddPolicy("OrderRead", policy => policy.RequireClaim("permissions", "order-read"))
    .AddPolicy("OrderWrite", policy => policy.RequireClaim("permissions", "order-write"))
    .AddPolicy("SeniorOnly", policy => policy.RequireClaim("role", "Senior"));

builder.Services.AddFluentValidationAutoValidation();

builder.Services.AddValidatorsFromAssemblyContaining<ProductValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<OrderValidator>();

builder.Services.AddSingleton<IProductService, ProductServiceImpl>();
builder.Services.AddSingleton<IOrderService, OrderServiceImpl>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddOpenApiDocument();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseOpenApi();
    app.UseSwaggerUi();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

//app.UseMiddleware<ApiKeyMiddleware>();

app.Run();
