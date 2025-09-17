using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HajSebn.FormationModels;
using HajSebn.Repositories.IRepositories;

namespace HajSebn.Repositories
{
    public class NiveauRepository : INiveauRepository
    {
        private readonly FormationDbContext _context;

        public NiveauRepository(FormationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Niveau>> GetAllAsync()
        {
            return await _context.Niveaus
                .OrderBy(n => n.Idniveau)
                .ToListAsync();
        }

        public async Task<Niveau> GetByIdAsync(int id)
        {
            return await _context.Niveaus
                .Include(n => n.Preuveoperateurs)
                .FirstOrDefaultAsync(n => n.Idniveau == id);
        }

        public async Task<Niveau> GetByNomAsync(string nomNiveau)
        {
            return await _context.Niveaus
                .FirstOrDefaultAsync(n => n.Nomniveau.ToLower() == nomNiveau.ToLower());
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Niveaus
                .AnyAsync(n => n.Idniveau == id);
        }
    }
}