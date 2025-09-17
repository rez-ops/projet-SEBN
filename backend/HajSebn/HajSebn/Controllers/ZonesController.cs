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
    public class ZonesController : ControllerBase
    {
        private readonly IZoneService _zoneService;

        public ZonesController(IZoneService zoneService)
        {
            _zoneService = zoneService;
        }

        // GET: api/Zones
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Zone>>> GetAllZones()
        {
            try
            {
                var zones = await _zoneService.GetAllAsync();
                return Ok(zones);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne : {ex.Message}");
            }
        }

        // GET: api/Zones/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Zone>> GetZoneById(int id)
        {
            try
            {
                var zone = await _zoneService.GetByIdAsync(id);
                if (zone == null)
                    return NotFound("Zone introuvable");

                return Ok(zone);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne : {ex.Message}");
            }
        }

        // GET: api/Zones/nom/NomDeZone
        [HttpGet("nom/{nomZone}")]
        public async Task<ActionResult<Zone>> GetZoneByNom(string nomZone)
        {
            try
            {
                var zone = await _zoneService.GetByNomAsync(nomZone);
                if (zone == null)
                    return NotFound("Zone introuvable");

                return Ok(zone);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne : {ex.Message}");
            }
        }

        // GET: api/Zones/5/preuves/count
        [HttpGet("{id}/preuves/count")]
        public async Task<ActionResult<int>> GetPreuvesCountByZone(int id)
        {
            try
            {
                var count = await _zoneService.CountPreuvesByZoneAsync(id);
                return Ok(count);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne : {ex.Message}");
            }
        }

        // POST: api/Zones
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Zone>> CreateZone([FromBody] Zone zone)
        {
            try
            {
                // Implémentez CreateAsync dans votre service si nécessaire
                // var createdZone = await _zoneService.CreateAsync(zone);
                // return CreatedAtAction(nameof(GetZoneById), new { id = createdZone.Idzone }, createdZone);
                return StatusCode(501, "Non implémenté");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/Zones/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateZone(int id, [FromBody] Zone zone)
        {
            try
            {
                if (id != zone.Idzone)
                    return BadRequest("ID mismatch");

                // Implémentez UpdateAsync dans votre service si nécessaire
                // await _zoneService.UpdateAsync(zone);
                return StatusCode(501, "Non implémenté");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE: api/Zones/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteZone(int id)
        {
            try
            {
                // Implémentez DeleteAsync dans votre service si nécessaire
                // await _zoneService.DeleteAsync(id);
                return StatusCode(501, "Non implémenté");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}