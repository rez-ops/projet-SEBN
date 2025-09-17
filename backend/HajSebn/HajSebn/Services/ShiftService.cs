using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HajSebn.FormationModels;
using HajSebn.Repositories.IRepositories;
using HajSebn.Services.IServices;

namespace HajSebn.Services
{
    public class ShiftService : IShiftService
    {
        private readonly IShiftRepository _shiftRepo;

        public ShiftService(IShiftRepository shiftRepo)
        {
            _shiftRepo = shiftRepo;
        }

        public async Task<IEnumerable<Shift>> GetAllShiftsAsync()
        {
            return await _shiftRepo.GetAllWithPersonnelAsync();
        }

        public async Task<Shift> GetShiftDetailsAsync(int id)
        {
            return await _shiftRepo.GetByIdWithDetailsAsync(id)
                ?? throw new Exception("Shift introuvable");
        }

        public async Task<Dictionary<string, (int Formateurs, int Operateurs)>> GetPersonnelStatsAsync()
        {
            var stats = new Dictionary<string, (int, int)>();
            var shifts = await _shiftRepo.GetAllWithPersonnelAsync();

            foreach (var shift in shifts)
            {
                stats.Add(shift.Nomshift, (shift.Formateurs.Count, shift.Operateurs.Count));
            }

            return stats;
        }
    }
}