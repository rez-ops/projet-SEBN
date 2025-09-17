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
    [Authorize]
    public class ShiftsController : ControllerBase
    {
        private readonly IShiftService _shiftService;

        public ShiftsController(IShiftService shiftService)
        {
            _shiftService = shiftService;
        }

        // GET: api/Shifts
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Shift>>> GetAllShifts()
        {
            try
            {
                var shifts = await _shiftService.GetAllShiftsAsync();
                return Ok(shifts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne : {ex.Message}");
            }
        }

        // GET: api/Shifts/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Shift>> GetShiftById(int id)
        {
            try
            {
                var shift = await _shiftService.GetShiftDetailsAsync(id);
                return Ok(shift);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        // GET: api/Shifts/stats/personnel
        [HttpGet("stats/personnel")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<Dictionary<string, (int Formateurs, int Operateurs)>>> GetPersonnelStatistics()
        {
            try
            {
                var stats = await _shiftService.GetPersonnelStatsAsync();
                return Ok(stats);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne : {ex.Message}");
            }
        }

        // POST: api/Shifts
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Shift>> CreateShift([FromBody] Shift shift)
        {
            try
            {
                // Implémentez CreateShiftAsync dans votre service si nécessaire
                // var createdShift = await _shiftService.CreateShiftAsync(shift);
                // return CreatedAtAction(nameof(GetShiftById), new { id = createdShift.Idshift }, createdShift);
                return StatusCode(501, "Non implémenté");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/Shifts/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateShift(int id, [FromBody] Shift shift)
        {
            try
            {
                // Implémentez UpdateShiftAsync dans votre service si nécessaire
                // await _shiftService.UpdateShiftAsync(shift);
                return StatusCode(501, "Non implémenté");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE: api/Shifts/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteShift(int id)
        {
            try
            {
                // Implémentez DeleteShiftAsync dans votre service si nécessaire
                // await _shiftService.DeleteShiftAsync(id);
                return StatusCode(501, "Non implémenté");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}