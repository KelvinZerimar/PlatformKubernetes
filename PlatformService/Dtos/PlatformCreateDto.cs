namespace PlatformService.Dtos
{
    public sealed record PlatformCreateDto
    {
        public required string? name { get; init; }
        public required string? Publisher { get; init; }
        public required string? Cost { get; init; }
    }
}