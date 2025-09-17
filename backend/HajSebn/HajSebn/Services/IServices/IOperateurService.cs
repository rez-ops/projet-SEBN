using System.Collections.Generic;
using System.Threading.Tasks;
using HajSebn.FormationModels;

namespace HajSebn.Services.IServices
{
    public interface IOperateurService
    {
        // CRUD
        Task CreateOperateurAsync(Operateur operateur);
        Task UpdateOperateurAsync(Operateur operateur);
        Task DeleteOperateurAsync(int matricule);

        // Récupération
        Task<Operateur> GetOperateurAsync(int matricule);
        Task<Operateur> GetOperateurWithCompetencesAsync(int matricule);
        Task<IEnumerable<Operateur>> GetOperateursByShiftAsync(int shiftId);

        // Gestion des compétences
        Task ValidateCompetenceAsync(int matricule, int preuveId, int niveau);
        Task<bool> CheckCompetenceAsync(int matricule, int preuveId, int niveauRequis);
        Task<int> GetMaxCompetenceLevelAsync(int matricule, int preuveId);
        Task<int> GetValidatedCompetencesCountAsync(int matricule);

        // Statistiques
        Task<Dictionary<string, int>> GetOperatorsStatsByShiftAsync();
        Task<Dictionary<int, int>> GetCompetenceProgressAsync(int matricule);
    }
}