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

        public IEnumerable<Platform> GetAllPlatforms()
        {
            return _context.Platforms.ToList();
        }

        public async Task<IEnumerable<Platform>> GetAllPlatformsAsync(CancellationToken cancellationToken)
        {
            return await _context.Platforms.ToListAsync(cancellationToken);
        }

        public Platform? GetPlatformById(int id)
        {
            return _context.Platforms.FirstOrDefault(p=>p.Id == id);
        }

        public async Task<Platform?> GetPlatformByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.Platforms.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        }

        public bool SaveChanges()
        {
            return (_context.SaveChanges() >= 0);
        }

        public async Task<bool> SaveChangesAsync(CancellationToken cancellationToken)
        {
            return await _context.SaveChangesAsync(cancellationToken) >= 0;
        }
    }

}