using System.ComponentModel.DataAnnotations;

namespace PlatformsService.Models
{
    public class Platform
    {
        [Key]
        [Required]
        public int Id { get; set; }

        public required string? name { get; set; }

        public required string? Publisher { get; set; }

        public required string? Cost { get; set; }
}
}
