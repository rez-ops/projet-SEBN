using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HajSebn.FormationModels;
using Microsoft.EntityFrameworkCore;
using HajSebn.Repositories.IRepositories;

namespace HajSebn.Repositories
{
    public class PreuveFormationRepository : IPreuveFormationRepository
    {
        private readonly FormationDbContext _context;

        public PreuveFormationRepository(FormationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Preuveformation>> GetAllAsync()
        {
            return await _context.Preuveformations
                .Include(p => p.CreateurNavigation)
                .Include(p => p.IdthemeNavigation)
                .Include(p => p.IdzoneNavigation)
                .Include(p => p.Preuveoperateurs)
                    .ThenInclude(po => po.IdniveauNavigation)
                .ToListAsync();
        }

        public async Task<Preuveformation> GetByIdAsync(int id)
        {
            return await _context.Preuveformations
                .Include(p => p.CreateurNavigation)
                .Include(p => p.IdthemeNavigation)
                .Include(p => p.IdzoneNavigation)
                .Include(p => p.Preuveoperateurs)
                    .ThenInclude(po => po.MatriculeoperateurNavigation)
                .Include(p => p.Preuveoperateurs)
                    .ThenInclude(po => po.IdniveauNavigation)
                .FirstOrDefaultAsync(p => p.Idpreuve == id);
        }

        public async Task<IEnumerable<Preuveformation>> GetByFormateurAsync(int formateurId)
        {
            return await _context.Preuveformations
                .Where(p => p.Createur == formateurId)
                .Include(p => p.CreateurNavigation)  // ← AJOUTEZ CETTE LIGNE
                .Include(p => p.IdthemeNavigation)
                .Include(p => p.IdzoneNavigation)
                .ToListAsync();
        }

        public async Task<IEnumerable<Preuveformation>> GetByZoneAsync(int zoneId)
        {
            return await _context.Preuveformations
                .Where(p => p.Idzone == zoneId)
                .Include(p => p.CreateurNavigation)
                .Include(p => p.IdthemeNavigation)
                .ToListAsync();
        }

        public async Task<IEnumerable<Preuveformation>> GetByThemeAsync(int themeId)
        {
            return await _context.Preuveformations
                .Where(p => p.Idtheme == themeId)
                .Include(p => p.CreateurNavigation)
                .Include(p => p.IdzoneNavigation)
                .ToListAsync();
        }

        public async Task AddAsync(Preuveformation preuve)
        {
            await _context.Preuveformations.AddAsync(preuve);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Preuveformation preuve)
        {
            _context.Preuveformations.Update(preuve);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var preuve = await GetByIdAsync(id);
            if (preuve != null)
            {
                _context.Preuveformations.Remove(preuve);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Preuveformations.AnyAsync(p => p.Idpreuve == id);
        }

        public async Task<int> CountByFormateurAsync(int formateurId)
        {
            return await _context.Preuveformations
                .CountAsync(p => p.Createur == formateurId);
        }
    }
}