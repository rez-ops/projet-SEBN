using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HajSebn.FormationModels;
using HajSebn.Repositories.IRepositories;
using System;

namespace HajSebn.Repositories
{
    public class OperateurRepository : IOperateurRepository
    {
        private readonly FormationDbContext _context;

        public OperateurRepository(FormationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Operateur operateur)
        {
            await _context.Operateurs.AddAsync(operateur);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Operateur operateur)
        {
            _context.Operateurs.Update(operateur);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int matricule)
        {
            var operateur = await GetByIdAsync(matricule);
            if (operateur != null)
            {
                _context.Operateurs.Remove(operateur);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Operateur> GetByIdAsync(int matricule)
        {
            return await _context.Operateurs
                .Include(o => o.IdshiftNavigation)
                .FirstOrDefaultAsync(o => o.Matricule == matricule);
        }

        public async Task<Operateur> GetByIdWithCompetencesAsync(int matricule)
        {
            return await _context.Operateurs
                .Include(o => o.IdshiftNavigation)
                .Include(o => o.Preuveoperateurs)
                    .ThenInclude(po => po.IdniveauNavigation)
                .Include(o => o.Preuveoperateurs)
                    .ThenInclude(po => po.IdpreuveNavigation)
                .FirstOrDefaultAsync(o => o.Matricule == matricule);
        }

        public async Task<IEnumerable<Operateur>> GetByShiftAsync(int shiftId)
        {
            return await _context.Operateurs
                .Where(o => o.Idshift == shiftId)
                .Include(o => o.Preuveoperateurs)
                .OrderBy(o => o.Nom)
                .ThenBy(o => o.Prenom)
                .ToListAsync();
        }

        public async Task<int> GetNiveauMaxAtteintAsync(int matricule, int preuveId)
        {
            return await _context.Preuveoperateurs
                .Where(po => po.Matriculeoperateur == matricule &&
                             po.Idpreuve == preuveId &&
                             po.Valide == true) // Ensure Valide is compared to true
                .MaxAsync(po => (int?)po.Idniveau) ?? 0;
        }

        public async Task<bool> HasCompetenceAsync(int matricule, int preuveId, int niveauRequis)
        {
            return await _context.Preuveoperateurs
                .AnyAsync(po => po.Matriculeoperateur == matricule &&
                               po.Idpreuve == preuveId &&
                               po.Idniveau >= niveauRequis &&
                               (po.Valide ?? false)); // Convert null to false
        }
        public async Task<int> CountCompetencesValideesAsync(int matricule)
        {
            return await _context.Preuveoperateurs
                .CountAsync(po => po.Matriculeoperateur == matricule && po.Valide == true);
        }

        public async Task<Dictionary<string, int>> GetStatsByShiftAsync()
        {
            var stats = new Dictionary<string, int>();
            var shifts = await _context.Shifts.ToListAsync();

            foreach (var shift in shifts)
            {
                var count = await _context.Operateurs
                    .CountAsync(o => o.Idshift == shift.Idshift);
                stats.Add(shift.Nomshift, count);
            }

            return stats;
        }
    }
}