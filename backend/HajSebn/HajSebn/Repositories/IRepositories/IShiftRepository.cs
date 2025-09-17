using System.Collections.Generic;
using System.Threading.Tasks;
using HajSebn.FormationModels;

namespace HajSebn.Repositories.IRepositories
{
    public interface IShiftRepository
    {
        Task<IEnumerable<Shift>> GetAllWithPersonnelAsync();
        Task<Shift> GetByIdWithDetailsAsync(int id);
        Task<Shift> GetByNomAsync(string nomShift);
        Task<int> CountFormateursAsync(int shiftId);
        Task<int> CountOperateursAsync(int shiftId);
        Task<Dictionary<string, int>> GetPersonnelStatisticsAsync();
    }
}