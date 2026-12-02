
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using PlatformService.Features.Platforms.GetPlatformById;
using PlatformService.Features.Platforms.ListPlatforms;
using PlatformService.Features.Platforms.CreatePlatform;
using PlatformsService.Data;
using PlatformsService.Profiles;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(opt => 
    opt.UseInMemoryDatabase("InMem"));
builder.Services.AddScoped<IPlatformRepo, PlatformRepo>();
builder.Services.AddAutoMapper(cfg => cfg.AddMaps(typeof(PlatformsProfile)));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
PrepDb.PrepPopulation(app);
var platformEndpoints = app.MapGroup("/Api/Platforms");
platformEndpoints.MapListPlatforms();
platformEndpoints.MapGetPlatformById();
platformEndpoints.MapCreatePlatform();

app.Run();


