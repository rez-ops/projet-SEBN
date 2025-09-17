using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using HajSebn.FormationModels;
using HajSebn.Services.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HajSebn.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PreuvesOperateurController : ControllerBase
    {
        private readonly IPreuveOperateurService _preuveOperateurService;

        public PreuvesOperateurController(IPreuveOperateurService preuveOperateurService)
        {
            _preuveOperateurService = preuveOperateurService;
        }

        // POST: api/PreuvesOperateur
        // Enhanced Controller with better error handling
        [HttpPost]
        [Authorize(Roles = "Admin,Formateur")]
        public async Task<ActionResult<Preuveoperateur>> CreatePreuveOperateur([FromBody] CreatePreuveOperateurRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var preuveOperateur = new Preuveoperateur
                {
                    Matriculeoperateur = request.Matriculeoperateur,
                    Idpreuve = request.Idpreuve,
                    Idniveau = request.Idniveau,
                    Datepassage = request.Datepassage,
                    Valide = request.Valide
                };

                await _preuveOperateurService.AddAsync(preuveOperateur);

                var result = await _preuveOperateurService.GetByIdAsync(
                    preuveOperateur.Matriculeoperateur,
                    preuveOperateur.Idpreuve,
                    preuveOperateur.Idniveau);

                return CreatedAtAction(nameof(GetPreuveOperateur), new
                {
                    operateurId = result.Matriculeoperateur,
                    preuveId = result.Idpreuve,
                    niveauId = result.Idniveau
                }, result);
            }
            catch (ArgumentException ex)
            {
                // Handle validation errors with specific messages
                return BadRequest(new
                {
                    error = "Validation Error",
                    message = ex.Message,
                    details = "Please verify that all referenced entities exist in the database."
                });
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("23503") == true)
            {
                // Handle foreign key constraint violations specifically
                return BadRequest(new
                {
                    error = "Foreign Key Constraint Violation",
                    message = "One or more referenced entities do not exist.",
                    details = "Please verify that the operateur, preuve, and niveau exist in the database.",
                    requestData = new
                    {
                        matriculeoperateur = request.Matriculeoperateur,
                        idpreuve = request.Idpreuve,
                        idniveau = request.Idniveau
                    }
                });
            }
            catch (Exception ex)
            {
                // Log the full exception for debugging
                Console.WriteLine($"Erreur complète: {ex}");
                return BadRequest(new
                {
                    error = "Internal Server Error",
                    message = ex.Message
                });
            }
        }

        // PUT: api/PreuvesOperateur
        [HttpPut]
        [Authorize(Roles = "Admin,Formateur")]
        public async Task<IActionResult> UpdatePreuveOperateur([FromBody] Preuveoperateur preuveOperateur)
        {
            try
            {
                await _preuveOperateurService.UpdateAsync(preuveOperateur);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE: api/PreuvesOperateur/5/10/2
        [HttpDelete("{operateurId}/{preuveId}/{niveauId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeletePreuveOperateur(int operateurId, int preuveId, int niveauId)
        {
            try
            {
                await _preuveOperateurService.DeleteAsync(operateurId, preuveId, niveauId);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET: api/PreuvesOperateur/5/10/2
        [HttpGet("{operateurId}/{preuveId}/{niveauId}")]
        public async Task<ActionResult<Preuveoperateur>> GetPreuveOperateur(int operateurId, int preuveId, int niveauId)
        {
            try
            {
                var preuve = await _preuveOperateurService.GetByIdAsync(operateurId, preuveId, niveauId);
                return Ok(preuve);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        // GET: api/PreuvesOperateur/operateur/5
        [HttpGet("operateur/{operateurId}")]
        public async Task<ActionResult<IEnumerable<Preuveoperateur>>> GetByOperateur(int operateurId)
        {
            try
            {
                var preuves = await _preuveOperateurService.GetByOperateurAsync(operateurId);
                return Ok(preuves);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        // GET: api/PreuvesOperateur/preuve/10
        [HttpGet("preuve/{preuveId}")]
        public async Task<ActionResult<IEnumerable<Preuveoperateur>>> GetByPreuve(int preuveId)
        {
            try
            {
                var preuves = await _preuveOperateurService.GetByPreuveAsync(preuveId);
                return Ok(preuves);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        // GET: api/PreuvesOperateur/operateur/5/preuve/10
        [HttpGet("operateur/{operateurId}/preuve/{preuveId}")]
        public async Task<ActionResult<IEnumerable<Preuveoperateur>>> GetByOperateurAndPreuve(int operateurId, int preuveId)
        {
            try
            {
                var preuves = await _preuveOperateurService.GetByOperateurAndPreuveAsync(operateurId, preuveId);
                return Ok(preuves);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        // POST: api/PreuvesOperateur/validate
        [HttpPost("validate")]
        [Authorize(Roles = "Admin,Formateur")]
        public async Task<IActionResult> ValidateNiveau([FromBody] ValidateNiveauRequest request)
        {
            try
            {
                await _preuveOperateurService.ValidateNiveauAsync(
                    request.OperateurId,
                    request.PreuveId,
                    request.NiveauId);

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET: api/PreuvesOperateur/check-validation/5/10/2
        [HttpGet("check-validation/{operateurId}/{preuveId}/{niveauId}")]
        public async Task<ActionResult<bool>> IsNiveauValidated(int operateurId, int preuveId, int niveauId)
        {
            try
            {
                var isValidated = await _preuveOperateurService.IsNiveauValidatedAsync(operateurId, preuveId, niveauId);
                return Ok(isValidated);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET: api/PreuvesOperateur/max-niveau/5/10
        [HttpGet("max-niveau/{operateurId}/{preuveId}")]
        public async Task<ActionResult<int>> GetMaxNiveauAtteint(int operateurId, int preuveId)
        {
            try
            {
                var maxNiveau = await _preuveOperateurService.GetMaxNiveauAtteintAsync(operateurId, preuveId);
                return Ok(maxNiveau);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET: api/PreuvesOperateur/progress-by-operateur/10
        [HttpGet("progress-by-operateur/{preuveId}")]
        public async Task<ActionResult<Dictionary<int, int>>> GetProgressByOperateur(int preuveId)
        {
            try
            {
                var progress = await _preuveOperateurService.GetProgressByOperateurAsync(preuveId);
                return Ok(progress);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET: api/PreuvesOperateur/progress-by-preuve/5
        [HttpGet("progress-by-preuve/{operateurId}")]
        public async Task<ActionResult<Dictionary<int, int>>> GetProgressByPreuve(int operateurId)
        {
            try
            {
                var progress = await _preuveOperateurService.GetProgressByPreuveAsync(operateurId);
                return Ok(progress);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }

    public class ValidateNiveauRequest
    {
        public int OperateurId { get; set; }
        public int PreuveId { get; set; }
        public int NiveauId { get; set; }
    }



    public class CreatePreuveOperateurRequest
    {
        [Required]
        public int Matriculeoperateur { get; set; }

        [Required]
        public int Idpreuve { get; set; }

        [Required]
        public int Idniveau { get; set; }

        [Required]
        public DateTime Datepassage { get; set; }

        public bool? Valide { get; set; }
    }
}