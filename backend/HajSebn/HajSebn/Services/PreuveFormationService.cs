using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HajSebn.FormationModels;
using HajSebn.Repositories.IRepositories;
using HajSebn.Services.IServices;

namespace HajSebn.Services
{
    public class PreuveFormationService : IPreuveFormationService
    {
        private readonly IPreuveFormationRepository _preuveRepo;
        private readonly IFormateurRepository _formateurRepo;
        private readonly IThemeFormationRepository _themeRepo;
        private readonly IZoneRepository _zoneRepo;
        private readonly IPreuveOperateurRepository _preuveOperateurRepo;

        public PreuveFormationService(
            IPreuveFormationRepository preuveRepo,
            IFormateurRepository formateurRepo,
            IThemeFormationRepository themeRepo,
            IZoneRepository zoneRepo,
            IPreuveOperateurRepository preuveOperateurRepo)
        {
            _preuveRepo = preuveRepo;
            _formateurRepo = formateurRepo;
            _themeRepo = themeRepo;
            _zoneRepo = zoneRepo;
            _preuveOperateurRepo = preuveOperateurRepo;
        }

        public async Task<Preuveformation> CreatePreuveAsync(Preuveformation preuve)
        {
            // Vérifier l'existence des entités référencées
            var formateur = await _formateurRepo.GetByIdAsync(preuve.Createur);
            if (formateur == null)
                throw new Exception("Formateur introuvable");

            var theme = await _themeRepo.GetByIdAsync(preuve.Idtheme);
            if (theme == null)
                throw new Exception("Thème introuvable");

            var zone = await _zoneRepo.GetByIdAsync(preuve.Idzone);
            if (zone == null)
                throw new Exception("Zone introuvable");

            // Remplir les propriétés de navigation
            preuve.CreateurNavigation = formateur;
            preuve.IdthemeNavigation = theme;
            preuve.IdzoneNavigation = zone;
            preuve.Preuveoperateurs = new List<Preuveoperateur>();

            await _preuveRepo.AddAsync(preuve);
            return preuve;
        }

        public async Task UpdatePreuveAsync(Preuveformation preuve)
        {
            var existing = await _preuveRepo.GetByIdAsync(preuve.Idpreuve);
            if (existing == null)
                throw new Exception("Preuve introuvable");

            await _preuveRepo.UpdateAsync(preuve);
        }

        public async Task DeletePreuveAsync(int id)
        {
            var preuve = await _preuveRepo.GetByIdAsync(id);
            if (preuve == null)
                throw new Exception("Preuve introuvable");

            if (await _preuveOperateurRepo.GetByPreuveAsync(id) is var operateurs && operateurs.Any())
                throw new Exception("Impossible de supprimer une preuve avec des validations");

            await _preuveRepo.DeleteAsync(id);
        }

        public async Task<Preuveformation> GetPreuveDetailsAsync(int id)
        {
            return await _preuveRepo.GetByIdAsync(id)
                ?? throw new Exception("Preuve introuvable");
        }

        public async Task<IEnumerable<Preuveformation>> GetPreuvesByFormateurAsync(int formateurId)
        {
            if (!await _formateurRepo.ExistsAsync(formateurId))
                throw new Exception("Formateur introuvable");

            return await _preuveRepo.GetByFormateurAsync(formateurId);
        }

        public async Task<IEnumerable<Preuveformation>> GetPreuvesByZoneAsync(int zoneId)
        {
            return await _preuveRepo.GetByZoneAsync(zoneId);
        }

        public async Task<IEnumerable<Preuveformation>> GetPreuvesByThemeAsync(int themeId)
        {
            return await _preuveRepo.GetByThemeAsync(themeId);
        }

        public async Task<int> CountByFormateurAsync(int formateurId)
        {
            return await _preuveRepo.CountByFormateurAsync(formateurId);
        }

        public async Task<bool> ValidateOperateurForPreuveAsync(int preuveId, int operateurId, int niveau)
        {
            await _preuveOperateurRepo.ValidateNiveauAsync(operateurId, preuveId, niveau);
            return true;
        }

























        public async Task<IEnumerable<Operateur>> GetOperateursForPreuveAsync(int preuveId)
        {
            return await _preuveOperateurRepo.GetOperateursByPreuveAsync(preuveId);
        }

        public async Task AddOperateurToPreuveAsync(int preuveId, int operateurId)
        {
            // Vérifier si la relation existe déjà
            var existing = await _preuveOperateurRepo.ExistsAsync(operateurId, preuveId, 1);
            if (existing)
                throw new Exception("L'opérateur est déjà associé à cette preuve");

            // Créer la relation avec le niveau 1 par défaut
            var preuveOperateur = new Preuveoperateur
            {
                Matriculeoperateur = operateurId,
                Idpreuve = preuveId,
                Idniveau = 1, // Niveau par défaut
                Datepassage = DateTime.Now,
                Valide = false
            };

            await _preuveOperateurRepo.AddAsync(preuveOperateur);
        }

        public async Task RemoveOperateurFromPreuveAsync(int preuveId, int operateurId)
        {
            // Supprimer tous les niveaux pour cet opérateur et cette preuve
            await _preuveOperateurRepo.DeleteByOperateurAndPreuveAsync(operateurId, preuveId);
        }
    }
}