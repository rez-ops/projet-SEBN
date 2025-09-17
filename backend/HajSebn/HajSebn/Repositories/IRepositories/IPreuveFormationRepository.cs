using HajSebn.FormationModels;

namespace HajSebn.Repositories.IRepositories
{
    public interface IPreuveFormationRepository
    {
        Task<IEnumerable<Preuveformation>> GetAllAsync();
        Task<Preuveformation> GetByIdAsync(int id);
        Task<IEnumerable<Preuveformation>> GetByFormateurAsync(int formateurId);
        Task<IEnumerable<Preuveformation>> GetByZoneAsync(int zoneId);
        Task<IEnumerable<Preuveformation>> GetByThemeAsync(int themeId);
        Task AddAsync(Preuveformation preuve);
        Task UpdateAsync(Preuveformation preuve);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<int> CountByFormateurAsync(int formateurId);













        
    }
}
