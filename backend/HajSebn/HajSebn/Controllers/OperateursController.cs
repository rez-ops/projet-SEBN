using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HajSebn.FormationModels;
using HajSebn.Services.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HajSebn.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Sécurise tous les endpoints par défaut
    public class OperateursController : ControllerBase
    {
        private readonly IOperateurService _operateurService;

        public OperateursController(IOperateurService operateurService)
        {
            _operateurService = operateurService;
        }

        // GET: api/Operateurs
        [HttpGet]
        [Authorize(Roles = "Admin,Formateur")] // Seuls Admin et Manager peuvent lister tous les opérateurs
        public async Task<ActionResult<IEnumerable<Operateur>>> GetAllOperateurs(int shiftId)
        {
            try
            {
                var operateurs = await _operateurService.GetOperateursByShiftAsync(shiftId); // 0 pour tous
                return Ok(operateurs);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne : {ex.Message}");
            }
        }

        // GET: api/Operateurs/5
        [HttpGet("{matricule}")]
        public async Task<ActionResult<Operateur>> GetOperateur(int matricule)
        {
            try
            {
                var operateur = await _operateurService.GetOperateurAsync(matricule);
                return Ok(operateur);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        // GET: api/Operateurs/5/competences
        [HttpGet("{matricule}/competences")]
        public async Task<ActionResult<Operateur>> GetOperateurWithCompetences(int matricule)
        {
            try
            {
                var operateur = await _operateurService.GetOperateurWithCompetencesAsync(matricule);
                return Ok(operateur);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        // POST: api/Operateurs
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Operateur>> CreateOperateur([FromBody] Operateur operateur)
        {
            try
            {
                await _operateurService.CreateOperateurAsync(operateur);
                return CreatedAtAction(nameof(GetOperateur), new { matricule = operateur.Matricule }, operateur);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/Operateurs/5
        [HttpPut("{matricule}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> UpdateOperateur(int matricule, [FromBody] Operateur operateur)
        {
            if (matricule != operateur.Matricule)
                return BadRequest("Matricule mismatch");

            try
            {
                await _operateurService.UpdateOperateurAsync(operateur);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE: api/Operateurs/5
        [HttpDelete("{matricule}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteOperateur(int matricule)
        {
            try
            {
                await _operateurService.DeleteOperateurAsync(matricule);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // POST: api/Operateurs/5/validate-competence
        [HttpPost("{matricule}/validate-competence")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> ValidateCompetence(int matricule, [FromBody] ValidateCompetenceRequest request)
        {
            try
            {
                await _operateurService.ValidateCompetenceAsync(matricule, request.PreuveId, request.Niveau);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET: api/Operateurs/5/check-competence
        [HttpGet("{matricule}/check-competence")]
        public async Task<ActionResult<bool>> CheckCompetence(int matricule, [FromQuery] int preuveId, [FromQuery] int niveauRequis)
        {
            try
            {
                var hasCompetence = await _operateurService.CheckCompetenceAsync(matricule, preuveId, niveauRequis);
                return Ok(hasCompetence);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET: api/Operateurs/5/max-competence-level
        [HttpGet("{matricule}/max-competence-level")]
        public async Task<ActionResult<int>> GetMaxCompetenceLevel(int matricule, [FromQuery] int preuveId)
        {
            try
            {
                var niveauMax = await _operateurService.GetMaxCompetenceLevelAsync(matricule, preuveId);
                return Ok(niveauMax);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET: api/Operateurs/5/competences-count
        [HttpGet("{matricule}/competences-count")]
        public async Task<ActionResult<int>> GetValidatedCompetencesCount(int matricule)
        {
            try
            {
                var count = await _operateurService.GetValidatedCompetencesCountAsync(matricule);
                return Ok(count);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET: api/Operateurs/stats-by-shift
        [HttpGet("stats-by-shift")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<Dictionary<string, int>>> GetOperatorsStatsByShift()
        {
            try
            {
                var stats = await _operateurService.GetOperatorsStatsByShiftAsync();
                return Ok(stats);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // GET: api/Operateurs/5/competence-progress
        [HttpGet("{matricule}/competence-progress")]
        public async Task<ActionResult<Dictionary<int, int>>> GetCompetenceProgress(int matricule)
        {
            try
            {
                var progress = await _operateurService.GetCompetenceProgressAsync(matricule);
                return Ok(progress);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }

    // Classe helper pour la validation de compétence
    public class ValidateCompetenceRequest
    {
        public int PreuveId { get; set; }
        public int Niveau { get; set; }
    }
}