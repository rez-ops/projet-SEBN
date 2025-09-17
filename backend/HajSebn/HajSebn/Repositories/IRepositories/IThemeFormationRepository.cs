using System.Collections.Generic;
using System.Threading.Tasks;
using HajSebn.FormationModels;

namespace HajSebn.Repositories.IRepositories
{
    public interface IThemeFormationRepository
    {
        Task<IEnumerable<Themeformation>> GetAllAsync();
        Task<Themeformation> GetByIdAsync(int id);
        Task<Themeformation> GetByNomAsync(string nomTheme);
        Task<bool> ExistsAsync(int id);
        Task<int> CountPreuvesByThemeAsync(int themeId);
        Task<IEnumerable<Preuveformation>> GetPreuvesByThemeAsync(int themeId);
    }
}