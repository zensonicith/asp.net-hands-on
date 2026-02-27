using FluentValidation;
using FluentValidation.AspNetCore;
using MyWebApi.Services;
using MyWebApi.Utils.CustomPipeline;
using MyWebApi.Utils.CustomValidtors;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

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
app.UseAuthorization();

app.MapControllers();

app.UseMiddleware<ApiKeyMiddleware>();

app.Run();
