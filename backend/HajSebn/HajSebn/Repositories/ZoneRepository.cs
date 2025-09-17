using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HajSebn.FormationModels;
using HajSebn.Repositories.IRepositories;

namespace HajSebn.Repositories
{
    public class ZoneRepository : IZoneRepository
    {
        private readonly FormationDbContext _context;

        public ZoneRepository(FormationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Zone>> GetAllAsync()
        {
            return await _context.Zones
                .Include(z => z.Preuveformations)
                .OrderBy(z => z.Idzone)
                .ToListAsync();
        }

        public async Task<Zone> GetByIdAsync(int id)
        {
            return await _context.Zones
                .Include(z => z.Preuveformations)
                    .ThenInclude(p => p.CreateurNavigation)
                .FirstOrDefaultAsync(z => z.Idzone == id);
        }

        public async Task<Zone> GetByNomAsync(string nomZone)
        {
            return await _context.Zones
                .FirstOrDefaultAsync(z => z.Nomzone.ToLower() == nomZone.ToLower());
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Zones
                .AnyAsync(z => z.Idzone == id);
        }

        public async Task<int> CountPreuvesByZoneAsync(int zoneId)
        {
            return await _context.Preuveformations
                .CountAsync(p => p.Idzone == zoneId);
        }
    }
}