using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HajSebn.FormationModels;
using HajSebn.Repositories.IRepositories;
using System;

namespace HajSebn.Repositories
{
    public class ShiftRepository : IShiftRepository
    {
        private readonly FormationDbContext _context;

        public ShiftRepository(FormationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Shift>> GetAllWithPersonnelAsync()
        {
            return await _context.Shifts
                .Include(s => s.Formateurs)
                .Include(s => s.Operateurs)
                .OrderBy(s => s.Idshift)
                .ToListAsync();
        }

        public async Task<Shift> GetByIdWithDetailsAsync(int id)
        {
            return await _context.Shifts
                .Include(s => s.Formateurs)
                    .ThenInclude(f => f.Preuveformations)
                .Include(s => s.Operateurs)
                    .ThenInclude(o => o.Preuveoperateurs)
                        .ThenInclude(po => po.IdpreuveNavigation)
                .FirstOrDefaultAsync(s => s.Idshift == id);
        }

        public async Task<Shift> GetByNomAsync(string nomShift)
        {
            return await _context.Shifts
                .FirstOrDefaultAsync(s => s.Nomshift.ToLower() == nomShift.ToLower());
        }

        public async Task<int> CountFormateursAsync(int shiftId)
        {
            return await _context.Formateurs
                .CountAsync(f => f.Idshift == shiftId);
        }

        public async Task<int> CountOperateursAsync(int shiftId)
        {
            return await _context.Operateurs
                .CountAsync(o => o.Idshift == shiftId);
        }

        public async Task<Dictionary<string, int>> GetPersonnelStatisticsAsync()
        {
            var stats = new Dictionary<string, int>();
            var shifts = await _context.Shifts.ToListAsync();

            foreach (var shift in shifts)
            {
                var formateursCount = await CountFormateursAsync(shift.Idshift);
                var operateursCount = await CountOperateursAsync(shift.Idshift);
                stats.Add($"{shift.Nomshift} (Formateurs)", formateursCount);
                stats.Add($"{shift.Nomshift} (Opérateurs)", operateursCount);
            }

            return stats;
        }
    }
}