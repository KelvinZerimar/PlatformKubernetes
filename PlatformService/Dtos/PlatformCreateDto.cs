using System.ComponentModel.DataAnnotations;

namespace PlatformService.Dtos
{   
    public class PlatformCreateDto{
 
        public required string? name { get; set; }

        public required string? Publisher { get; set; }

        public required string? Cost { get; set; }
    }
}