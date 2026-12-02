using Microsoft.EntityFrameworkCore;
using PlatformsService.Models;

namespace PlatformsService.Data
{
    public class PlatformRepo : IPlatformRepo
    {
        private readonly AppDbContext _context;

        public PlatformRepo(AppDbContext context)
        {
            _context = context;
        } 
        public void CreatePlatform(Platform plat)
        {
            if(plat == null)
            {
                throw new ArgumentNullException(nameof(plat));
            }

            _context.Platforms.Add(plat);
        }

        public Task<List<Platform>> GetAllPlatformsAsync(CancellationToken cancellationToken)
        {
            return _context.Platforms.ToListAsync(cancellationToken);
        }

        public Task<Platform?> GetPlatformByIdAsync(int id, CancellationToken cancellationToken)
        {
            return _context.Platforms.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        }

        public async Task<bool> SaveChangesAsync(CancellationToken cancellationToken)
        {
            return await _context.SaveChangesAsync(cancellationToken) >= 0;
        }
    }

}