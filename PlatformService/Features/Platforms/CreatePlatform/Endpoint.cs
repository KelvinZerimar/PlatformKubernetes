using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using PlatformService.Dtos;
using PlatformsService.Data;
using PlatformsService.Dtos;
using PlatformsService.Models;

namespace PlatformService.Features.Platforms.CreatePlatform;

public static class Endpoint
{
    public static RouteGroupBuilder MapCreatePlatform(this RouteGroupBuilder group)
    {
        group.MapPost("/", Handle)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest);
        return group;
    }

    private static async Task<CreatedAtRoute<PlatformReadDto>> Handle(
        PlatformCreateDto request,
        IPlatformRepo repository,
        IMapper mapper,
        CancellationToken cancellationToken)
    {
        var platform = mapper.Map<Platform>(request);
        repository.CreatePlatform(platform);
        await repository.SaveChangesAsync(cancellationToken);

        var response = mapper.Map<PlatformReadDto>(platform);
        return TypedResults.CreatedAtRoute(response, "GetPlatformById", new { id = response.Id });
    }
}
