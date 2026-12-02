using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using PlatformsService.Data;
using PlatformsService.Dtos;

namespace PlatformService.Features.Platforms.GetPlatformById;

public static class Endpoint
{
    public static RouteGroupBuilder MapGetPlatformById(this RouteGroupBuilder group)
    {
        group.MapGet("/{id:int}", Handle)
            .WithName("GetPlatformById");
        return group;
    }

    private static async Task<Results<Ok<PlatformReadDto>, NotFound>> Handle(
        int id,
        IPlatformRepo repository,
        IMapper mapper,
        CancellationToken cancellationToken)
    {
        var platform = await repository.GetPlatformByIdAsync(id, cancellationToken);
        return platform is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(mapper.Map<PlatformReadDto>(platform));
    }
}
