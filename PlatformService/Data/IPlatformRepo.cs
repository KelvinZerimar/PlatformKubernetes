using PlatformsService.Models;

namespace PlatformsService.Data
{
    public interface IPlatformRepo
    {
        bool SaveChanges();
        Task<bool> SaveChangesAsync(CancellationToken cancellationToken);

        IEnumerable<Platform> GetAllPlatforms();
        Task<IEnumerable<Platform>> GetAllPlatformsAsync(CancellationToken cancellationToken);
        Platform? GetPlatformById(int id);
        Task<Platform?> GetPlatformByIdAsync(int id, CancellationToken cancellationToken);
        void CreatePlatform(Platform plat);
        
    }
}