using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using PlatformService.Dtos;
using PlatformsService.Dtos;
using Xunit;

namespace PlatformService.Tests;

public sealed class PlatformCreateEndpointTests
{
    private static readonly JsonSerializerOptions WebJson = new(JsonSerializerDefaults.Web);

    [Fact]
    public async Task CreatePlatformReturnsCreatedResourceAndLocation()
    {
        using var factory = new PlatformServiceFactory();
        using var client = factory.CreateClient();
        var request = new PlatformCreateDto
        {
            name = "Test Platform",
            Publisher = "Test Publisher",
            Cost = "Free"
        };

        var response = await client.PostAsJsonAsync("/Api/Platforms", request, WebJson);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<PlatformReadDto>(WebJson);
        Assert.NotNull(created);
        Assert.Equal("Test Platform", created.name);
        Assert.NotNull(response.Headers.Location);

        var locationResponse = await client.GetAsync(response.Headers.Location);
        var located = await locationResponse.Content.ReadFromJsonAsync<PlatformReadDto>(WebJson);
        Assert.Equal(HttpStatusCode.OK, locationResponse.StatusCode);
        Assert.NotNull(located);
        Assert.Equal(created.Id, located.Id);
    }

    [Fact]
    public async Task CreatePlatformRejectsMissingRequiredMember()
    {
        using var factory = new PlatformServiceFactory();
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{"publisher":"Test Publisher","cost":"Free"}""",
            Encoding.UTF8,
            "application/json");

        var response = await client.PostAsync("/Api/Platforms", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreatePlatformRejectsMalformedJson()
    {
        using var factory = new PlatformServiceFactory();
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{"name":""",
            Encoding.UTF8,
            "application/json");

        var response = await client.PostAsync("/Api/Platforms", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
