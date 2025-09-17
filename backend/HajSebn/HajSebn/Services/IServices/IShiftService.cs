using System.Collections.Generic;
using System.Threading.Tasks;
using HajSebn.FormationModels;

namespace HajSebn.Services.IServices
{
    public interface IShiftService
    {
        Task<IEnumerable<Shift>> GetAllShiftsAsync();
        Task<Shift> GetShiftDetailsAsync(int id);
        Task<Dictionary<string, (int Formateurs, int Operateurs)>> GetPersonnelStatsAsync();
    }
}