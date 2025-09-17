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
    public class NiveauxController : ControllerBase
    {
        private readonly INiveauService _niveauService;

        public NiveauxController(INiveauService niveauService)
        {
            _niveauService = niveauService;
        }

        // GET: api/Niveaux
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Niveau>>> GetAllNiveaux()
        {
            try
            {
                var niveaux = await _niveauService.GetAllNiveauxAsync();
                return Ok(niveaux);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne : {ex.Message}");
            }
        }

        // GET: api/Niveaux/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Niveau>> GetNiveauById(int id)
        {
            try
            {
                var niveau = await _niveauService.GetNiveauByIdAsync(id);
                return Ok(niveau);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        // GET: api/Niveaux/nom/Expert
        [HttpGet("nom/{nomNiveau}")]
        public async Task<ActionResult<Niveau>> GetNiveauByNom(string nomNiveau)
        {
            try
            {
                var niveau = await _niveauService.GetNiveauByNomAsync(nomNiveau);
                return Ok(niveau);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        // GET: api/Niveaux/exists/5
        [HttpGet("exists/{id}")]
        public async Task<ActionResult<bool>> NiveauExists(int id)
        {
            try
            {
                var exists = await _niveauService.NiveauExistsAsync(id);
                return Ok(exists);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne : {ex.Message}");
            }
        }

        // GET: api/Niveaux/dictionary
        [HttpGet("dictionary")]
        public async Task<ActionResult<Dictionary<int, string>>> GetNiveauxDictionary()
        {
            try
            {
                var dictionary = await _niveauService.GetNiveauxDictionaryAsync();
                return Ok(dictionary);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne : {ex.Message}");
            }
        }

        // POST: api/Niveaux
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Niveau>> CreateNiveau([FromBody] Niveau niveau)
        {
            try
            {
                // Implémentez cette méthode dans votre service si nécessaire
                // var createdNiveau = await _niveauService.CreateNiveauAsync(niveau);
                // return CreatedAtAction(nameof(GetNiveauById), new { id = createdNiveau.Idniveau }, createdNiveau);
                return StatusCode(501, "Non implémenté");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/Niveaux/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateNiveau(int id, [FromBody] Niveau niveau)
        {
            try
            {
                // Implémentez cette méthode dans votre service si nécessaire
                // await _niveauService.UpdateNiveauAsync(niveau);
                return StatusCode(501, "Non implémenté");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE: api/Niveaux/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteNiveau(int id)
        {
            try
            {
                // Implémentez cette méthode dans votre service si nécessaire
                // await _niveauService.DeleteNiveauAsync(id);
                return StatusCode(501, "Non implémenté");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}