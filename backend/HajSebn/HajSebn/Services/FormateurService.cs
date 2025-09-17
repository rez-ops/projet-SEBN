using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HajSebn.FormationModels;
using HajSebn.Repositories.IRepositories;
using HajSebn.Services.IServices;

namespace HajSebn.Services
{
    public class FormateurService : IFormateurService
    {
        private readonly IFormateurRepository _formateurRepository;
        private readonly IPreuveFormationRepository _preuveFormationRepository;

        public FormateurService(
            IFormateurRepository formateurRepository,
            IPreuveFormationRepository preuveFormationRepository)
        {
            _formateurRepository = formateurRepository;
            _preuveFormationRepository = preuveFormationRepository;
        }

        public async Task<IEnumerable<Formateur>> GetAllFormateursAsync()
        {
            return await _formateurRepository.GetAllAsync();
        }

        public async Task<Formateur> GetFormateurByIdAsync(int matricule)
        {
            return await _formateurRepository.GetByIdAsync(matricule);
        }

        public async Task<Formateur> GetFormateurByLoginAsync(string login)
        {
            return await _formateurRepository.GetByLoginAsync(login);
        }

        public async Task CreateFormateurAsync(Formateur formateur)
        {
            if (await _formateurRepository.LoginExistsAsync(formateur.Login))
                throw new System.Exception("Le login est déjà utilisé");

            await _formateurRepository.AddAsync(formateur);
        }

        public async Task UpdateFormateurAsync(Formateur formateur)
        {
            var existing = await _formateurRepository.GetByIdAsync(formateur.Matricule);
            if (existing == null)
                throw new System.Exception("Formateur introuvable");

            if (existing.Login != formateur.Login &&
                await _formateurRepository.LoginExistsAsync(formateur.Login))
                throw new System.Exception("Le nouveau login est déjà utilisé");

            await _formateurRepository.UpdateAsync(formateur);
        }

        public async Task DeleteFormateurAsync(int matricule)
        {
            var preuves = await _preuveFormationRepository.GetByFormateurAsync(matricule);
            if (preuves.Any())
                throw new System.Exception("Impossible de supprimer un formateur avec des preuves existantes");

            await _formateurRepository.DeleteAsync(matricule);
        }

        public async Task<bool> VerifyFormateurExistsAsync(int matricule)
        {
            return await _formateurRepository.ExistsAsync(matricule);
        }

        public async Task<bool> VerifyLoginAvailableAsync(string login)
        {
            return !await _formateurRepository.LoginExistsAsync(login);
        }

        public async Task<IEnumerable<Preuveformation>> GetPreuvesByFormateurAsync(int matricule)
        {
            if (!await _formateurRepository.ExistsAsync(matricule))
                throw new System.Exception("Formateur introuvable");

            return await _preuveFormationRepository.GetByFormateurAsync(matricule);
        }

        public async Task<int> GetNombrePreuvesCreeesAsync(int matricule)
        {
            if (!await _formateurRepository.ExistsAsync(matricule))
                return 0;

            return await _preuveFormationRepository.CountByFormateurAsync(matricule);
        }
    }
}