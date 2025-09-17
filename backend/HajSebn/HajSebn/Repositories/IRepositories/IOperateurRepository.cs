using System.Collections.Generic;
using System.Threading.Tasks;
using HajSebn.FormationModels;

namespace HajSebn.Repositories.IRepositories
{
    public interface IOperateurRepository
    {
        // CRUD de base
        Task AddAsync(Operateur operateur);
        Task UpdateAsync(Operateur operateur);
        Task DeleteAsync(int matricule);

        // Récupérations
        Task<Operateur> GetByIdAsync(int matricule);
        Task<Operateur> GetByIdWithCompetencesAsync(int matricule);
        Task<IEnumerable<Operateur>> GetByShiftAsync(int shiftId);

        // Gestion des compétences
        Task<int> GetNiveauMaxAtteintAsync(int matricule, int preuveId);
        Task<bool> HasCompetenceAsync(int matricule, int preuveId, int niveauRequis);
        Task<int> CountCompetencesValideesAsync(int matricule);

        // Statistiques
        Task<Dictionary<string, int>> GetStatsByShiftAsync();
    }
}