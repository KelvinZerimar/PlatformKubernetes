
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using PlatformsService.Data;
using PlatformsService.Profiles;
using PlatformService.Features.Platforms.CreatePlatform;
using PlatformService.Features.Platforms.GetPlatformById;
using PlatformService.Features.Platforms.ListPlatforms;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Add services to the container.
builder.Services.AddControllers();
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

var platforms = app.MapGroup("/Api/Platforms");
platforms.MapListPlatforms();
platforms.MapGetPlatformById();
platforms.MapCreatePlatform();

app.Run();


