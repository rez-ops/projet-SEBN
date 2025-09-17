using HajSebn.FormationModels;

namespace HajSebn.Services.IServices
{
    public interface IFormateurService
    {
        // Gestion des formateurs
        Task<IEnumerable<Formateur>> GetAllFormateursAsync();
        Task<Formateur> GetFormateurByIdAsync(int matricule);
        Task<Formateur> GetFormateurByLoginAsync(string login);
        Task CreateFormateurAsync(Formateur formateur);
        Task UpdateFormateurAsync(Formateur formateur);
        Task DeleteFormateurAsync(int matricule);

        // Validation métier
        Task<bool> VerifyFormateurExistsAsync(int matricule);
        Task<bool> VerifyLoginAvailableAsync(string login);

        // Fonctions spécifiques
        Task<IEnumerable<Preuveformation>> GetPreuvesByFormateurAsync(int matricule);
        Task<int> GetNombrePreuvesCreeesAsync(int matricule);
    }
}
