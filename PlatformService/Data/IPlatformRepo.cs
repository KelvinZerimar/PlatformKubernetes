using PlatformsService.Models;

namespace PlatformsService.Data
{
    public interface IPlatformRepo
    {
        Task<bool> SaveChangesAsync(CancellationToken cancellationToken);

        Task<List<Platform>> GetAllPlatformsAsync(CancellationToken cancellationToken);
        Task<Platform?> GetPlatformByIdAsync(int id, CancellationToken cancellationToken);
        void CreatePlatform(Platform plat);
        
    }
}