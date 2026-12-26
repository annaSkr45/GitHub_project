using Microsoft.EntityFrameworkCore;
using ProductManagement.API.Data;
using ProductManagement.API.Services;
using FluentValidation;
using Scalar.AspNetCore;
using ProductManagement.API.ErrorHandling;
using ProductManagement.API.Middleware;

using Microsoft.AspNetCore.HttpLogging;
using ProductManagement.API.Repositories;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Register AppDbContext with the connection string from appsettings.json
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddAutoMapper(cfg => { }, typeof(Program));

builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IFileStorageService, FileStorageService>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();


builder.Services.AddValidatorsFromAssemblyContaining<Program>();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddHttpLogging(option =>
{
    option.LoggingFields = HttpLoggingFields.RequestMethod
                        | HttpLoggingFields.RequestPath
                        | HttpLoggingFields.ResponseStatusCode
                        | HttpLoggingFields.Duration;

});

var app = builder.Build();


app.UseCorrelationId(); // перший у конвеєрі
app.UseRequestTiming();
app.UseHttpLogging();
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.Use(async (context, next) =>
{
    if (context.Request.Path == "/ping")
    {
        await context.Response.WriteAsync("pong");
        return;
    }

    await next();
});

app.Use(async (context, next) =>
{
    if (context.Request.Headers["X-Fail"] == "true")
        throw new InvalidOperationException("Boom from middleware");

    await next();
});

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();
app.Run();

