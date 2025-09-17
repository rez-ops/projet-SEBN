using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HajSebn.FormationModels;
using HajSebn.Repositories.IRepositories;
using HajSebn.Services.IServices;

namespace HajSebn.Services
{
    public class OperateurService : IOperateurService
    {
        private readonly IOperateurRepository _operateurRepo;
        private readonly IPreuveOperateurRepository _preuveOperateurRepo;
        private readonly IShiftRepository _shiftRepo;

        public OperateurService(
            IOperateurRepository operateurRepo,
            IPreuveOperateurRepository preuveOperateurRepo,
            IShiftRepository shiftRepo)
        {
            _operateurRepo = operateurRepo;
            _preuveOperateurRepo = preuveOperateurRepo;
            _shiftRepo = shiftRepo;
        }

        public async Task CreateOperateurAsync(Operateur operateur)
        {
            // Vérification que le shift existe
            var shiftExists = await _shiftRepo.GetByIdWithDetailsAsync(operateur.Idshift);
            if (shiftExists == null)
                throw new Exception("Le shift spécifié n'existe pas");

            await _operateurRepo.AddAsync(operateur);
        }

        public async Task UpdateOperateurAsync(Operateur operateur)
        {
            // Vérification que l'opérateur existe
            var existing = await _operateurRepo.GetByIdAsync(operateur.Matricule);
            if (existing == null)
                throw new Exception("Opérateur introuvable");

            // Vérification que le nouveau shift existe
            if (existing.Idshift != operateur.Idshift)
            {
                var newShift = await _shiftRepo.GetByIdWithDetailsAsync(operateur.Idshift);
                if (newShift == null)
                    throw new Exception("Le nouveau shift n'existe pas");
            }

            await _operateurRepo.UpdateAsync(operateur);
        }

        public async Task DeleteOperateurAsync(int matricule)
        {
            var competences = await _preuveOperateurRepo.GetByOperateurAsync(matricule);
            if (competences.Any())
                throw new Exception("Impossible de supprimer un opérateur avec des compétences validées");

            await _operateurRepo.DeleteAsync(matricule);
        }

        public async Task<Operateur> GetOperateurAsync(int matricule)
        {
            return await _operateurRepo.GetByIdAsync(matricule)
                ?? throw new Exception("Opérateur introuvable");
        }

        public async Task<Operateur> GetOperateurWithCompetencesAsync(int matricule)
        {
            return await _operateurRepo.GetByIdWithCompetencesAsync(matricule)
                ?? throw new Exception("Opérateur introuvable");
        }

        public async Task<IEnumerable<Operateur>> GetOperateursByShiftAsync(int shiftId)
        {
            // Vérification que le shift existe
            var shift = await _shiftRepo.GetByIdWithDetailsAsync(shiftId);
            if (shift == null)
                throw new Exception("Shift introuvable");

            return await _operateurRepo.GetByShiftAsync(shiftId);
        }

        public async Task ValidateCompetenceAsync(int matricule, int preuveId, int niveau)
        {
            await _preuveOperateurRepo.ValidateNiveauAsync(matricule, preuveId, niveau);
        }

        public async Task<bool> CheckCompetenceAsync(int matricule, int preuveId, int niveauRequis)
        {
            return await _operateurRepo.HasCompetenceAsync(matricule, preuveId, niveauRequis);
        }

        public async Task<int> GetMaxCompetenceLevelAsync(int matricule, int preuveId)
        {
            return await _operateurRepo.GetNiveauMaxAtteintAsync(matricule, preuveId);
        }

        public async Task<int> GetValidatedCompetencesCountAsync(int matricule)
        {
            return await _operateurRepo.CountCompetencesValideesAsync(matricule);
        }

        public async Task<Dictionary<string, int>> GetOperatorsStatsByShiftAsync()
        {
            // Utilisation directe du repository Shift
            return await _shiftRepo.GetPersonnelStatisticsAsync();
        }

        public async Task<Dictionary<int, int>> GetCompetenceProgressAsync(int matricule)
        {
            return await _preuveOperateurRepo.GetProgressByPreuveAsync(matricule);
        }
    }
}