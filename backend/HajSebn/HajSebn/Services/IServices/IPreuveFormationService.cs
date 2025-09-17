using System.Collections.Generic;
using System.Threading.Tasks;
using HajSebn.FormationModels;

namespace HajSebn.Services.IServices
{
    public interface IPreuveFormationService
    {
        Task<Preuveformation> CreatePreuveAsync(Preuveformation preuve);
        Task UpdatePreuveAsync(Preuveformation preuve);
        Task DeletePreuveAsync(int id);
        Task<Preuveformation> GetPreuveDetailsAsync(int id);
        Task<IEnumerable<Preuveformation>> GetPreuvesByFormateurAsync(int formateurId);
        Task<IEnumerable<Preuveformation>> GetPreuvesByZoneAsync(int zoneId);
        Task<IEnumerable<Preuveformation>> GetPreuvesByThemeAsync(int themeId);
        Task<int> CountByFormateurAsync(int formateurId);
        Task<bool> ValidateOperateurForPreuveAsync(int preuveId, int operateurId, int niveau);
















        Task<IEnumerable<Operateur>> GetOperateursForPreuveAsync(int preuveId);
        Task AddOperateurToPreuveAsync(int preuveId, int operateurId);
        Task RemoveOperateurFromPreuveAsync(int preuveId, int operateurId);
    }
}