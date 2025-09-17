using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HajSebn.FormationModels;
using HajSebn.Repositories.IRepositories;

namespace HajSebn.Repositories
{
    public class ThemeFormationRepository : IThemeFormationRepository
    {
        private readonly FormationDbContext _context;

        public ThemeFormationRepository(FormationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Themeformation>> GetAllAsync()
        {
            return await _context.Themeformations
                .Include(t => t.Preuveformations)
                .OrderBy(t => t.Idtheme)
                .ToListAsync();
        }

        public async Task<Themeformation> GetByIdAsync(int id)
        {
            return await _context.Themeformations
                .Include(t => t.Preuveformations)
                    .ThenInclude(p => p.CreateurNavigation)
                .Include(t => t.Preuveformations)
                    .ThenInclude(p => p.IdzoneNavigation)
                .FirstOrDefaultAsync(t => t.Idtheme == id);
        }

        public async Task<Themeformation> GetByNomAsync(string nomTheme)
        {
            return await _context.Themeformations
                .FirstOrDefaultAsync(t => t.Nomtheme.ToLower() == nomTheme.ToLower());
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Themeformations
                .AnyAsync(t => t.Idtheme == id);
        }

        public async Task<int> CountPreuvesByThemeAsync(int themeId)
        {
            return await _context.Preuveformations
                .CountAsync(p => p.Idtheme == themeId);
        }

        public async Task<IEnumerable<Preuveformation>> GetPreuvesByThemeAsync(int themeId)
        {
            return await _context.Preuveformations
                .Where(p => p.Idtheme == themeId)
                .Include(p => p.CreateurNavigation)
                .Include(p => p.IdzoneNavigation)
                .OrderBy(p => p.Datecreation)
                .ToListAsync();
        }
    }
}