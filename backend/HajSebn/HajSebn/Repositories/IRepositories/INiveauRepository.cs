using System.Collections.Generic;
using System.Threading.Tasks;
using HajSebn.FormationModels;

namespace HajSebn.Repositories.IRepositories
{
    public interface INiveauRepository
    {
        Task<IEnumerable<Niveau>> GetAllAsync();
        Task<Niveau> GetByIdAsync(int id);
        Task<Niveau> GetByNomAsync(string nomNiveau);
        Task<bool> ExistsAsync(int id);
    }
}