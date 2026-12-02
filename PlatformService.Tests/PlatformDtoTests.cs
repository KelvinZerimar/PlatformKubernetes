using System.Text.Json;
using PlatformService.Dtos;
using PlatformsService.Dtos;
using Xunit;

namespace PlatformService.Tests;

public sealed class PlatformDtoTests
{
    private static readonly JsonSerializerOptions WebJson = new(JsonSerializerDefaults.Web);

    [Fact]
    public void CreateDtoRetainsRequiredJsonMembersAndCanBeCopiedWithoutChangingOriginal()
    {
        var dto = JsonSerializer.Deserialize<PlatformCreateDto>(
            """{"name":"Kubernetes","publisher":"CNCF","cost":"Free"}""",
            WebJson);

        Assert.NotNull(dto);
        Assert.Equal("Kubernetes", dto.name);
        Assert.Equal("CNCF", dto.Publisher);
        Assert.Equal("Free", dto.Cost);

        var updated = new PlatformCreateDto
        {
            name = dto.name,
            Publisher = dto.Publisher,
            Cost = "Paid"
        };

        Assert.Equal("Free", dto.Cost);
        Assert.Equal("Paid", updated.Cost);
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<PlatformCreateDto>(
            """{"publisher":"CNCF","cost":"Free"}""",
            WebJson));
    }

    [Fact]
    public void ReadDtoSerializesWithTheExistingJsonMemberNamesAndCanBeCopied()
    {
        var dto = new PlatformReadDto
        {
            Id = 7,
            name = "Kubernetes",
            Publisher = "CNCF",
            Cost = "Free"
        };

        var updated = new PlatformReadDto
        {
            Id = dto.Id,
            name = dto.name,
            Publisher = dto.Publisher,
            Cost = "Paid"
        };

        Assert.Equal("""{"id":7,"name":"Kubernetes","publisher":"CNCF","cost":"Free"}""",
            JsonSerializer.Serialize(dto, WebJson));
        Assert.Equal("Free", dto.Cost);
        Assert.Equal("Paid", updated.Cost);
    }
}
