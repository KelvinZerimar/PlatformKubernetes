using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using PlatformsService.Data;
using PlatformsService.Dtos;

namespace PlatformService.Features.Platforms.ListPlatforms;

public static class Endpoint
{
    public static RouteGroupBuilder MapListPlatforms(this RouteGroupBuilder group)
    {
        group.MapGet("/", Handle);
        return group;
    }

    private static async Task<Ok<List<PlatformReadDto>>> Handle(
        IPlatformRepo repository,
        IMapper mapper,
        CancellationToken cancellationToken)
    {
        var platforms = await repository.GetAllPlatformsAsync(cancellationToken);
        return TypedResults.Ok(mapper.Map<List<PlatformReadDto>>(platforms));
    }
}
