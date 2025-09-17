using HajSebn.FormationModels;

namespace HajSebn.Repositories.IRepositories
{
    public interface IFormateurRepository
    {
        Task<IEnumerable<Formateur>> GetAllAsync();
        Task<Formateur> GetByIdAsync(int matricule);
        Task<Formateur> GetByLoginAsync(string login);
        Task AddAsync(Formateur formateur);
        Task UpdateAsync(Formateur formateur);
        Task DeleteAsync(int matricule);
        Task<bool> ExistsAsync(int matricule);
        Task<bool> LoginExistsAsync(string login);
    }
}
