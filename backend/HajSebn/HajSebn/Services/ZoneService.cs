// Service
using System.Collections.Generic;
using System.Threading.Tasks;
using HajSebn.FormationModels;
using HajSebn.Repositories.IRepositories;
using HajSebn.Services.IServices;

namespace HajSebn.Services
{
    public class ZoneService : IZoneService
    {
        private readonly IZoneRepository _zoneRepository;

        public ZoneService(IZoneRepository zoneRepository)
        {
            _zoneRepository = zoneRepository;
        }

        public async Task<IEnumerable<Zone>> GetAllAsync()
        {
            return await _zoneRepository.GetAllAsync();
        }

        public async Task<Zone> GetByIdAsync(int id)
        {
            return await _zoneRepository.GetByIdAsync(id);
        }

        public async Task<Zone> GetByNomAsync(string nomZone)
        {
            return await _zoneRepository.GetByNomAsync(nomZone);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _zoneRepository.ExistsAsync(id);
        }

        public async Task<int> CountPreuvesByZoneAsync(int zoneId)
        {
            return await _zoneRepository.CountPreuvesByZoneAsync(zoneId);
        }
    }
}