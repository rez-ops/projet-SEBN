// Service
using System.Collections.Generic;
using System.Threading.Tasks;
using HajSebn.FormationModels;
using HajSebn.Repositories.IRepositories;
using HajSebn.Services.IServices;

namespace HajSebn.Services
{
    public class ThemeFormationService : IThemeFormationService
    {
        private readonly IThemeFormationRepository _themeFormationRepository;

        public ThemeFormationService(IThemeFormationRepository themeFormationRepository)
        {
            _themeFormationRepository = themeFormationRepository;
        }

        public async Task<IEnumerable<Themeformation>> GetAllAsync()
        {
            return await _themeFormationRepository.GetAllAsync();
        }

        public async Task<Themeformation> GetByIdAsync(int id)
        {
            return await _themeFormationRepository.GetByIdAsync(id);
        }

        public async Task<Themeformation> GetByNomAsync(string nomTheme)
        {
            return await _themeFormationRepository.GetByNomAsync(nomTheme);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _themeFormationRepository.ExistsAsync(id);
        }

        public async Task<int> CountPreuvesByThemeAsync(int themeId)
        {
            return await _themeFormationRepository.CountPreuvesByThemeAsync(themeId);
        }

        public async Task<IEnumerable<Preuveformation>> GetPreuvesByThemeAsync(int themeId)
        {
            return await _themeFormationRepository.GetPreuvesByThemeAsync(themeId);
        }
    }
}