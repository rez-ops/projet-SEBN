using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HajSebn.FormationModels;
using HajSebn.Repositories.IRepositories;
using HajSebn.Services.IServices;

namespace HajSebn.Services
{
    public class NiveauService : INiveauService
    {
        private readonly INiveauRepository _niveauRepository;

        public NiveauService(INiveauRepository niveauRepository)
        {
            _niveauRepository = niveauRepository;
        }

        public async Task<IEnumerable<Niveau>> GetAllNiveauxAsync()
        {
            return await _niveauRepository.GetAllAsync();
        }

        public async Task<Niveau> GetNiveauByIdAsync(int id)
        {
            return await _niveauRepository.GetByIdAsync(id)
                ?? throw new System.Exception("Niveau introuvable");
        }

        public async Task<Niveau> GetNiveauByNomAsync(string nomNiveau)
        {
            return await _niveauRepository.GetByNomAsync(nomNiveau)
                ?? throw new System.Exception("Niveau introuvable");
        }

        public async Task<bool> NiveauExistsAsync(int id)
        {
            return await _niveauRepository.ExistsAsync(id);
        }

        public async Task<Dictionary<int, string>> GetNiveauxDictionaryAsync()
        {
            var niveaux = await _niveauRepository.GetAllAsync();
            return niveaux.ToDictionary(n => n.Idniveau, n => n.Nomniveau);
        }
    }
}