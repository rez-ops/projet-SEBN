using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HajSebn.FormationModels;
using HajSebn.Repositories.IRepositories;

namespace HajSebn.Repositories
{
    public class PreuveOperateurRepository : IPreuveOperateurRepository
    {
        private readonly FormationDbContext _context;

        public PreuveOperateurRepository(FormationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Preuveoperateur preuveOperateur)
        {
            // Désactiver temporairement le suivi des entités pour éviter la validation des navigations
            var entity = new Preuveoperateur
            {
                Matriculeoperateur = preuveOperateur.Matriculeoperateur,
                Idpreuve = preuveOperateur.Idpreuve,
                Idniveau = preuveOperateur.Idniveau,
                Datepassage = preuveOperateur.Datepassage,
                Valide = preuveOperateur.Valide
            };

            _context.Preuveoperateurs.Add(entity);

            // Désactiver la validation pour cette sauvegarde
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                // Log l'erreur complète pour le débogage
                var innerException = ex.InnerException?.Message ?? ex.Message;
                throw new Exception($"Erreur lors de l'ajout: {innerException}");
            }
        }

        public async Task UpdateAsync(Preuveoperateur preuveOperateur)
        {
            _context.Preuveoperateurs.Update(preuveOperateur);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int operateurId, int preuveId, int niveauId)
        {
            var po = await GetByIdAsync(operateurId, preuveId, niveauId);
            if (po != null)
            {
                _context.Preuveoperateurs.Remove(po);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Preuveoperateur> GetByIdAsync(int operateurId, int preuveId, int niveauId)
        {
            return await _context.Preuveoperateurs
                .Include(po => po.MatriculeoperateurNavigation)
                .Include(po => po.IdpreuveNavigation)
                    .ThenInclude(pf => pf.CreateurNavigation)
                .Include(po => po.IdniveauNavigation)
                .FirstOrDefaultAsync(po =>
                    po.Matriculeoperateur == operateurId &&
                    po.Idpreuve == preuveId &&
                    po.Idniveau == niveauId);
        }

        public async Task<IEnumerable<Preuveoperateur>> GetByOperateurAsync(int operateurId)
        {
            return await _context.Preuveoperateurs
                .Where(po => po.Matriculeoperateur == operateurId)
                .Include(po => po.IdpreuveNavigation)
                    .ThenInclude(pf => pf.CreateurNavigation)
                .Include(po => po.IdniveauNavigation)
                .OrderBy(po => po.IdpreuveNavigation.Nompreuve)
                .ThenBy(po => po.Idniveau)
                .ToListAsync();
        }

        public async Task<IEnumerable<Preuveoperateur>> GetByPreuveAsync(int preuveId)
        {
            return await _context.Preuveoperateurs
                .Where(po => po.Idpreuve == preuveId)
                .Include(po => po.MatriculeoperateurNavigation)
                .Include(po => po.IdniveauNavigation)
                .Include(po => po.IdpreuveNavigation)
                    .ThenInclude(pf => pf.CreateurNavigation)
                .OrderBy(po => po.MatriculeoperateurNavigation.Nom)
                .ThenBy(po => po.MatriculeoperateurNavigation.Prenom)
                .ThenBy(po => po.Idniveau)
                .ToListAsync();
        }

        public async Task<IEnumerable<Preuveoperateur>> GetByOperateurAndPreuveAsync(int operateurId, int preuveId)
        {
            return await _context.Preuveoperateurs
                .Where(po => po.Matriculeoperateur == operateurId && po.Idpreuve == preuveId)
                .Include(po => po.IdniveauNavigation)
                .Include(po => po.IdpreuveNavigation)
                    .ThenInclude(pf => pf.CreateurNavigation)
                .OrderBy(po => po.Idniveau)
                .ToListAsync();
        }

        public async Task<bool> ValidateNiveauAsync(int operateurId, int preuveId, int niveauId)
        {
            var preuveOperateur = await _context.Preuveoperateurs
                .FirstOrDefaultAsync(po =>
                    po.Matriculeoperateur == operateurId &&
                    po.Idpreuve == preuveId &&
                    po.Idniveau == niveauId);

            if (preuveOperateur == null)
            {
                preuveOperateur = new Preuveoperateur
                {
                    Matriculeoperateur = operateurId,
                    Idpreuve = preuveId,
                    Idniveau = niveauId,
                    Valide = true,
                    Datepassage = DateTime.Now
                };
                await AddAsync(preuveOperateur);
            }
            else
            {
                preuveOperateur.Valide = true;
                preuveOperateur.Datepassage = DateTime.Now;
                await UpdateAsync(preuveOperateur);
            }

            return true;
        }

        public async Task<bool> IsNiveauValidatedAsync(int operateurId, int preuveId, int niveauId)
        {
            return await _context.Preuveoperateurs
                .AnyAsync(po =>
                    po.Matriculeoperateur == operateurId &&
                    po.Idpreuve == preuveId &&
                    po.Idniveau == niveauId &&
                    po.Valide == true); // Ensure Valide is compared to true
        }

        public async Task<int> GetMaxNiveauAtteintAsync(int operateurId, int preuveId)
        {
            var maxNiveau = await _context.Preuveoperateurs
                .Where(po =>
                    po.Matriculeoperateur == operateurId &&
                    po.Idpreuve == preuveId &&
                    po.Valide == true) // Ensure Valide is compared to true
                .MaxAsync(po => (int?)po.Idniveau);

            return maxNiveau ?? 0;
        }

        public async Task<Dictionary<int, int>> GetProgressByOperateurAsync(int preuveId)
        {
            var results = await _context.Preuveoperateurs
.Where(po => po.Idpreuve == preuveId && po.Valide == true)
                .GroupBy(po => po.Matriculeoperateur)
                .Select(g => new { OperateurId = g.Key, Count = g.Count() })
                .ToListAsync();

            return results.ToDictionary(r => r.OperateurId, r => r.Count);
        }

        public async Task<Dictionary<int, int>> GetProgressByPreuveAsync(int operateurId)
        {
            var results = await _context.Preuveoperateurs
.Where(po => po.Matriculeoperateur == operateurId && po.Valide == true)
                .GroupBy(po => po.Idpreuve)
                .Select(g => new { PreuveId = g.Key, Count = g.Count() })
                .ToListAsync();

            return results.ToDictionary(r => r.PreuveId, r => r.Count);
        }






















        public async Task<IEnumerable<Operateur>> GetOperateursByPreuveAsync(int preuveId)
        {
            return await _context.Preuveoperateurs
                .Where(po => po.Idpreuve == preuveId)
                .Include(po => po.MatriculeoperateurNavigation)
                .Select(po => po.MatriculeoperateurNavigation)
                .Distinct()
                .ToListAsync();
        }

        public async Task<bool> ExistsAsync(int operateurId, int preuveId, int niveauId)
        {
            return await _context.Preuveoperateurs
                .AnyAsync(po =>
                    po.Matriculeoperateur == operateurId &&
                    po.Idpreuve == preuveId &&
                    po.Idniveau == niveauId);
        }

        public async Task DeleteByOperateurAndPreuveAsync(int operateurId, int preuveId)
        {
            var relations = await _context.Preuveoperateurs
                .Where(po => po.Matriculeoperateur == operateurId && po.Idpreuve == preuveId)
                .ToListAsync();

            _context.Preuveoperateurs.RemoveRange(relations);
            await _context.SaveChangesAsync();
        }
    }
}