using System.Collections.Generic;
using System.Threading.Tasks;
using HajSebn.FormationModels;

namespace HajSebn.Repositories.IRepositories
{
    public interface IPreuveOperateurRepository
    {
        // CRUD de base
        Task AddAsync(Preuveoperateur preuveOperateur);
        Task UpdateAsync(Preuveoperateur preuveOperateur);
        Task DeleteAsync(int operateurId, int preuveId, int niveauId);

        // Récupérations
        Task<Preuveoperateur> GetByIdAsync(int operateurId, int preuveId, int niveauId);
        Task<IEnumerable<Preuveoperateur>> GetByOperateurAsync(int operateurId);
        Task<IEnumerable<Preuveoperateur>> GetByPreuveAsync(int preuveId);
        Task<IEnumerable<Preuveoperateur>> GetByOperateurAndPreuveAsync(int operateurId, int preuveId);

        // Fonctions spécifiques au scénario
        Task<bool> ValidateNiveauAsync(int operateurId, int preuveId, int niveauId);
        Task<bool> IsNiveauValidatedAsync(int operateurId, int preuveId, int niveauId);
        Task<int> GetMaxNiveauAtteintAsync(int operateurId, int preuveId);

        // Statistiques
        Task<Dictionary<int, int>> GetProgressByOperateurAsync(int preuveId);
        Task<Dictionary<int, int>> GetProgressByPreuveAsync(int operateurId);
















        Task<IEnumerable<Operateur>> GetOperateursByPreuveAsync(int preuveId);
        Task<bool> ExistsAsync(int operateurId, int preuveId, int niveauId);
        Task DeleteByOperateurAndPreuveAsync(int operateurId, int preuveId);
    }
}