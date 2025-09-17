using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HajSebn.FormationModels;
using Microsoft.EntityFrameworkCore;
using HajSebn.Repositories.IRepositories;

namespace HajSebn.Repositories
{
    public class FormateurRepository : IFormateurRepository
    {
        private readonly FormationDbContext _context;

        public FormateurRepository(FormationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Formateur>> GetAllAsync()
        {
            return await _context.Formateurs
                .Include(f => f.IdshiftNavigation)
                .ToListAsync();
        }

        public async Task<Formateur> GetByIdAsync(int matricule)
        {
            return await _context.Formateurs
                .Include(f => f.IdshiftNavigation)
                .FirstOrDefaultAsync(f => f.Matricule == matricule);
        }

        public async Task<Formateur> GetByLoginAsync(string login)
        {
            return await _context.Formateurs
                .Include(f => f.IdshiftNavigation)
                .FirstOrDefaultAsync(f => f.Login == login);
        }

        public async Task AddAsync(Formateur formateur)
        {
            await _context.Formateurs.AddAsync(formateur);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Formateur formateur)
        {
            _context.Formateurs.Update(formateur);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int matricule)
        {
            var formateur = await GetByIdAsync(matricule);
            if (formateur != null)
            {
                _context.Formateurs.Remove(formateur);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int matricule)
        {
            return await _context.Formateurs.AnyAsync(f => f.Matricule == matricule);
        }

        public async Task<bool> LoginExistsAsync(string login)
        {
            return await _context.Formateurs.AnyAsync(f => f.Login == login);
        }
    }
}