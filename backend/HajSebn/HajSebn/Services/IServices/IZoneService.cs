// IService
using System.Collections.Generic;
using System.Threading.Tasks;
using HajSebn.FormationModels;

namespace HajSebn.Services.IServices
{
    public interface IZoneService
    {
        Task<IEnumerable<Zone>> GetAllAsync();
        Task<Zone> GetByIdAsync(int id);
        Task<Zone> GetByNomAsync(string nomZone);
        Task<bool> ExistsAsync(int id);
        Task<int> CountPreuvesByZoneAsync(int zoneId);
    }
}