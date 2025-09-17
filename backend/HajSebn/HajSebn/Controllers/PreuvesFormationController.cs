using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using HajSebn.FormationModels;
using HajSebn.Services.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HajSebn.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]
    public class PreuvesFormationController : ControllerBase
    {
        private readonly IPreuveFormationService _preuveFormationService;

        public PreuvesFormationController(IPreuveFormationService preuveFormationService)
        {
            _preuveFormationService = preuveFormationService;
        }

        // GET: api/PreuvesFormation
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Preuveformation>>> GetAllPreuves()
        {
            try
            {
                // Implémentez cette méthode dans votre service si nécessaire
                // Ou utilisez un filtre par défaut (ex: par zone/theme)
                var preuves = await _preuveFormationService.GetPreuvesByZoneAsync(0);
                return Ok(preuves);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne : {ex.Message}");
            }
        }

        // GET: api/PreuvesFormation/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Preuveformation>> GetPreuve(int id)
        {
            try
            {
                var preuve = await _preuveFormationService.GetPreuveDetailsAsync(id);
                return Ok(preuve);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        // POST: api/PreuvesFormation
        [HttpPost]
        [Authorize(Roles = "Admin,Formateur")]
        public async Task<ActionResult<Preuveformation>> CreatePreuve([FromBody] CreatePreuveRequest request)
        {
            try
            {
                // Utilisez GetLocalDate() au lieu de Datecreation directement
                var preuve = new Preuveformation
                {
                    Nompreuve = request.Nompreuve,
                    Idtheme = request.Idtheme,
                    Createur = request.Createur,
                    Idzone = request.Idzone,
                    Datecreation = request.GetLocalDate() // ← CORRECTION ICI
                };

                var createdPreuve = await _preuveFormationService.CreatePreuveAsync(preuve);
                return CreatedAtAction(nameof(GetPreuve), new { id = createdPreuve.Idpreuve }, createdPreuve);
            }
            catch (Exception ex)
            {
                // Afficher l'exception interne pour le débogage
                var innerExceptionMessage = ex.InnerException?.Message ?? ex.Message;
                Console.WriteLine($"Erreur détaillée: {innerExceptionMessage}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");

                return BadRequest(innerExceptionMessage);
            }
        }

        // PUT: api/PreuvesFormation/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Formateur")]
        public async Task<IActionResult> UpdatePreuve(int id, [FromBody] Preuveformation preuve)
        {
            if (id != preuve.Idpreuve)
                return BadRequest("ID mismatch");

            try
            {
                await _preuveFormationService.UpdatePreuveAsync(preuve);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE: api/PreuvesFormation/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeletePreuve(int id)
        {
            try
            {
                await _preuveFormationService.DeletePreuveAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET: api/PreuvesFormation/formateur/5
        [HttpGet("formateur/{formateurId}")]
        public async Task<ActionResult<IEnumerable<Preuveformation>>> GetPreuvesByFormateur(int formateurId)
        {
            try
            {
                var preuves = await _preuveFormationService.GetPreuvesByFormateurAsync(formateurId);
                return Ok(preuves);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        // GET: api/PreuvesFormation/zone/5
        [HttpGet("zone/{zoneId}")]
        public async Task<ActionResult<IEnumerable<Preuveformation>>> GetPreuvesByZone(int zoneId)
        {
            try
            {
                var preuves = await _preuveFormationService.GetPreuvesByZoneAsync(zoneId);
                return Ok(preuves);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        // GET: api/PreuvesFormation/theme/5
        [HttpGet("theme/{themeId}")]
        public async Task<ActionResult<IEnumerable<Preuveformation>>> GetPreuvesByTheme(int themeId)
        {
            try
            {
                var preuves = await _preuveFormationService.GetPreuvesByThemeAsync(themeId);
                return Ok(preuves);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        // GET: api/PreuvesFormation/formateur/5/count
        [HttpGet("formateur/{formateurId}/count")]
        public async Task<ActionResult<int>> CountPreuvesByFormateur(int formateurId)
        {
            try
            {
                var count = await _preuveFormationService.CountByFormateurAsync(formateurId);
                return Ok(count);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // POST: api/PreuvesFormation/validate
        [HttpPost("validate")]
        [Authorize(Roles = "Admin,Formateur")]
        public async Task<IActionResult> ValidateOperateurForPreuve([FromBody] ValidatePreuveRequest request)
        {
            try
            {
                await _preuveFormationService.ValidateOperateurForPreuveAsync(
                    request.PreuveId,
                    request.OperateurId,
                    request.Niveau);

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }









        // GET: api/PreuvesFormation/5/operateurs
        [HttpGet("{id}/operateurs")]
        public async Task<ActionResult<IEnumerable<Operateur>>> GetOperateursForPreuve(int id)
        {
            try
            {
                var operateurs = await _preuveFormationService.GetOperateursForPreuveAsync(id);
                return Ok(operateurs);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        // POST: api/PreuvesFormation/5/operateurs/123
        [HttpPost("{id}/operateurs/{operateurId}")]
        [Authorize(Roles = "Admin,Formateur")]
        public async Task<IActionResult> AddOperateurToPreuve(int id, int operateurId)
        {
            try
            {
                await _preuveFormationService.AddOperateurToPreuveAsync(id, operateurId);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE: api/PreuvesFormation/5/operateurs/123
        [HttpDelete("{id}/operateurs/{operateurId}")]
        [Authorize(Roles = "Admin,Formateur")]
        public async Task<IActionResult> RemoveOperateurFromPreuve(int id, int operateurId)
        {
            try
            {
                await _preuveFormationService.RemoveOperateurFromPreuveAsync(id, operateurId);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }













    }

    public class ValidatePreuveRequest
    {
        public int PreuveId { get; set; }
        public int OperateurId { get; set; }
        public int Niveau { get; set; }
    }
}
public class CreatePreuveRequest
{
    [Required]
    public string Nompreuve { get; set; } = null!;

    [Required]
    public int Idtheme { get; set; }

    [Required]
    public int Createur { get; set; }

    [Required]
    public int Idzone { get; set; }

    [Required]
    public DateTime Datecreation { get; set; }

    // Méthode pour convertir en DateTime local
    public DateTime GetLocalDate()
    {
        if (Datecreation.Kind == DateTimeKind.Utc)
        {
            return Datecreation.ToLocalTime();
        }
        return Datecreation;
    }
}