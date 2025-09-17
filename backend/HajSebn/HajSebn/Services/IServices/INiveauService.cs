using System.Collections.Generic;
using System.Threading.Tasks;
using HajSebn.FormationModels;

namespace HajSebn.Services.IServices
{
    public interface INiveauService
    {
        Task<IEnumerable<Niveau>> GetAllNiveauxAsync();
        Task<Niveau> GetNiveauByIdAsync(int id);
        Task<Niveau> GetNiveauByNomAsync(string nomNiveau);
        Task<bool> NiveauExistsAsync(int id);
        Task<Dictionary<int, string>> GetNiveauxDictionaryAsync();
    }
}