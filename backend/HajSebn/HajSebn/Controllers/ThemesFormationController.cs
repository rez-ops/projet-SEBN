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
    public class ThemesFormationController : ControllerBase
    {
        private readonly IThemeFormationService _themeFormationService;

        public ThemesFormationController(IThemeFormationService themeFormationService)
        {
            _themeFormationService = themeFormationService;
        }

        // GET: api/ThemesFormation
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Themeformation>>> GetAllThemes()
        {
            try
            {
                var themes = await _themeFormationService.GetAllAsync();
                return Ok(themes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne : {ex.Message}");
            }
        }

        // GET: api/ThemesFormation/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Themeformation>> GetThemeById(int id)
        {
            try
            {
                var theme = await _themeFormationService.GetByIdAsync(id);
                if (theme == null)
                    return NotFound("Thème introuvable");

                return Ok(theme);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne : {ex.Message}");
            }
        }

        // GET: api/ThemesFormation/nom/NomDuTheme
        [HttpGet("nom/{nomTheme}")]
        public async Task<ActionResult<Themeformation>> GetThemeByNom(string nomTheme)
        {
            try
            {
                var theme = await _themeFormationService.GetByNomAsync(nomTheme);
                if (theme == null)
                    return NotFound("Thème introuvable");

                return Ok(theme);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne : {ex.Message}");
            }
        }

        // GET: api/ThemesFormation/5/preuves/count
        [HttpGet("{id}/preuves/count")]
        public async Task<ActionResult<int>> GetPreuvesCountByTheme(int id)
        {
            try
            {
                var count = await _themeFormationService.CountPreuvesByThemeAsync(id);
                return Ok(count);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne : {ex.Message}");
            }
        }

        // GET: api/ThemesFormation/5/preuves
        [HttpGet("{id}/preuves")]
        public async Task<ActionResult<IEnumerable<Preuveformation>>> GetPreuvesByTheme(int id)
        {
            try
            {
                var preuves = await _themeFormationService.GetPreuvesByThemeAsync(id);
                return Ok(preuves);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne : {ex.Message}");
            }
        }

        // POST: api/ThemesFormation
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Themeformation>> CreateTheme([FromBody] Themeformation theme)
        {
            try
            {
                // Implémentez CreateAsync dans votre service si nécessaire
                // var createdTheme = await _themeFormationService.CreateAsync(theme);
                // return CreatedAtAction(nameof(GetThemeById), new { id = createdTheme.Idtheme }, createdTheme);
                return StatusCode(501, "Non implémenté");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/ThemesFormation/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateTheme(int id, [FromBody] Themeformation theme)
        {
            try
            {
                if (id != theme.Idtheme)
                    return BadRequest("ID mismatch");

                // Implémentez UpdateAsync dans votre service si nécessaire
                // await _themeFormationService.UpdateAsync(theme);
                return StatusCode(501, "Non implémenté");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE: api/ThemesFormation/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteTheme(int id)
        {
            try
            {
                // Implémentez DeleteAsync dans votre service si nécessaire
                // await _themeFormationService.DeleteAsync(id);
                return StatusCode(501, "Non implémenté");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}