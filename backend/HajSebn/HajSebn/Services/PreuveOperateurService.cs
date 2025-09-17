// Service
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HajSebn.FormationModels;
using HajSebn.Repositories.IRepositories;
using HajSebn.Services.IServices;

namespace HajSebn.Services
{
    public class PreuveOperateurService : IPreuveOperateurService
    {
        private readonly IPreuveOperateurRepository _preuveOperateurRepository;

        public PreuveOperateurService(IPreuveOperateurRepository preuveOperateurRepository)
        {
            _preuveOperateurRepository = preuveOperateurRepository;
        }

        public async Task AddAsync(Preuveoperateur preuveOperateur)
        {
            await _preuveOperateurRepository.AddAsync(preuveOperateur);
        }

        public async Task UpdateAsync(Preuveoperateur preuveOperateur)
        {
            await _preuveOperateurRepository.UpdateAsync(preuveOperateur);
        }

        public async Task DeleteAsync(int operateurId, int preuveId, int niveauId)
        {
            await _preuveOperateurRepository.DeleteAsync(operateurId, preuveId, niveauId);
        }

        public async Task<Preuveoperateur> GetByIdAsync(int operateurId, int preuveId, int niveauId)
        {
            return await _preuveOperateurRepository.GetByIdAsync(operateurId, preuveId, niveauId);
        }

        public async Task<IEnumerable<Preuveoperateur>> GetByOperateurAsync(int operateurId)
        {
            return await _preuveOperateurRepository.GetByOperateurAsync(operateurId);
        }

        public async Task<IEnumerable<Preuveoperateur>> GetByPreuveAsync(int preuveId)
        {
            return await _preuveOperateurRepository.GetByPreuveAsync(preuveId);
        }

        public async Task<IEnumerable<Preuveoperateur>> GetByOperateurAndPreuveAsync(int operateurId, int preuveId)
        {
            return await _preuveOperateurRepository.GetByOperateurAndPreuveAsync(operateurId, preuveId);
        }

        public async Task<bool> ValidateNiveauAsync(int operateurId, int preuveId, int niveauId)
        {
            return await _preuveOperateurRepository.ValidateNiveauAsync(operateurId, preuveId, niveauId);
        }

        public async Task<bool> IsNiveauValidatedAsync(int operateurId, int preuveId, int niveauId)
        {
            return await _preuveOperateurRepository.IsNiveauValidatedAsync(operateurId, preuveId, niveauId);
        }

        public async Task<int> GetMaxNiveauAtteintAsync(int operateurId, int preuveId)
        {
            return await _preuveOperateurRepository.GetMaxNiveauAtteintAsync(operateurId, preuveId);
        }

        public async Task<Dictionary<int, int>> GetProgressByOperateurAsync(int preuveId)
        {
            return await _preuveOperateurRepository.GetProgressByOperateurAsync(preuveId);
        }

        public async Task<Dictionary<int, int>> GetProgressByPreuveAsync(int operateurId)
        {
            return await _preuveOperateurRepository.GetProgressByPreuveAsync(operateurId);
        }
    }
}