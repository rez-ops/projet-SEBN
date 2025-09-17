using System.Collections.Generic;
using System.Threading.Tasks;
using HajSebn.FormationModels;

namespace HajSebn.Repositories.IRepositories
{
    public interface IZoneRepository
    {
        Task<IEnumerable<Zone>> GetAllAsync();
        Task<Zone> GetByIdAsync(int id);
        Task<Zone> GetByNomAsync(string nomZone);
        Task<bool> ExistsAsync(int id);
        Task<int> CountPreuvesByZoneAsync(int zoneId);
    }
}