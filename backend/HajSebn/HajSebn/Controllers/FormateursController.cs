using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using HajSebn.FormationModels;
using HajSebn.Services.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;


namespace HajSebn.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FormateursController : ControllerBase
    {
        private readonly IFormateurService _formateurService;
        private readonly IConfiguration _configuration;

        public FormateursController(IFormateurService formateurService, IConfiguration configuration)
        {
            _formateurService = formateurService;
            _configuration = configuration;
        }

        // GET: api/Formateurs
        [HttpGet]
        [Authorize(Roles = "Admin")] // Seul l'admin peut voir tous les formateurs
        public async Task<ActionResult<IEnumerable<Formateur>>> GetFormateurs()
        {
            var formateurs = await _formateurService.GetAllFormateursAsync();
            return Ok(formateurs);
        }

        // GET: api/Formateurs/5
        [HttpGet("{matricule}")]
        [Authorize] // Tous les utilisateurs authentifiés peuvent voir un formateur
        public async Task<ActionResult<Formateur>> GetFormateur(int matricule)
        {
            var formateur = await _formateurService.GetFormateurByIdAsync(matricule);

            if (formateur == null)
            {
                return NotFound();
            }

            // Seul l'admin ou le formateur lui-même peut voir les détails complets
            var currentUserMatricule = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var isAdmin = User.IsInRole("Admin");

            if (!isAdmin && currentUserMatricule != matricule)
            {
                return Forbid();
            }

            return formateur;
        }

        // POST: api/Formateurs
        [HttpPost]
        [Authorize(Roles = "Admin")] // Seul l'admin peut créer un formateur
        public async Task<ActionResult<Formateur>> PostFormateur(Formateur formateur)
        {
            try
            {
                await _formateurService.CreateFormateurAsync(formateur);
                return CreatedAtAction(nameof(GetFormateur), new { matricule = formateur.Matricule }, formateur);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/Formateurs/5
        [HttpPut("{matricule}")]
        [Authorize] // Tous les utilisateurs authentifiés peuvent modifier (avec restrictions)
        public async Task<IActionResult> PutFormateur(int matricule, Formateur formateur)
        {
            if (matricule != formateur.Matricule)
            {
                return BadRequest();
            }

            // Seul l'admin ou le formateur lui-même peut modifier
            var currentUserMatricule = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var isAdmin = User.IsInRole("Admin");

            if (!isAdmin && currentUserMatricule != matricule)
            {
                return Forbid();
            }

            try
            {
                await _formateurService.UpdateFormateurAsync(formateur);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE: api/Formateurs/5
        [HttpDelete("{matricule}")]
        [Authorize(Roles = "Admin")] // Seul l'admin peut supprimer un formateur
        public async Task<IActionResult> DeleteFormateur(int matricule)
        {
            try
            {
                await _formateurService.DeleteFormateurAsync(matricule);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // POST: api/Formateurs/login
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<string>> Login([FromBody] LoginModel loginModel)
        {
            var formateur = await _formateurService.GetFormateurByLoginAsync(loginModel.Login);

            if (formateur == null || formateur.Motdepasse != loginModel.Password) // Note: En production, utilisez le hashage des mots de passe
            {
                return Unauthorized("Login ou mot de passe incorrect");
            }

            var token = GenerateJwtToken(formateur);

            // Stocker le token dans un cookie HttpOnly sécurisé
            Response.Cookies.Append("AuthToken", token, new Microsoft.AspNetCore.Http.CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = Microsoft.AspNetCore.Http.SameSiteMode.None, // Important pour cross-site
                Expires = DateTime.UtcNow.AddHours(1),
                Path = "/"
            });

            return Ok(new
            {
                token,
                formateur.Matricule,
                formateur.Nom,
                formateur.Prenom,
                formateur.Role
            });
        }

        // POST: api/Formateurs/logout
        [HttpPost("logout")]
        
        public IActionResult Logout()
        {
            // Supprimer le cookie JWT
            Response.Cookies.Delete("AuthToken");
            return Ok("Déconnexion réussie");
        }

        // GET: api/Formateurs/5/preuves
        [HttpGet("{matricule}/preuves")]
        [Authorize] // Tous les utilisateurs authentifiés peuvent voir les preuves (avec restrictions)
        public async Task<ActionResult<IEnumerable<Preuveformation>>> GetPreuvesByFormateur(int matricule)
        {
            // Seul l'admin ou le formateur lui-même peut voir ses preuves
            var currentUserMatricule = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var isAdmin = User.IsInRole("Admin");

            if (!isAdmin && currentUserMatricule != matricule)
            {
                return Forbid();
            }

            var preuves = await _formateurService.GetPreuvesByFormateurAsync(matricule);
            return Ok(preuves);
        }

        private string GenerateJwtToken(Formateur formateur)
        {
            var secretKey = _configuration["JwtSettings:SecretKey"];
            if (string.IsNullOrEmpty(secretKey))
            {
                throw new InvalidOperationException("JWT SecretKey is not configured");
            }

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
        new Claim(ClaimTypes.NameIdentifier, formateur.Matricule.ToString()),
        new Claim(ClaimTypes.Name, formateur.Login),
        new Claim(ClaimTypes.Role, formateur.Role ?? "Formateur") // Ajout d'une valeur par défaut
    };

            var token = new JwtSecurityToken(
                issuer: _configuration["JwtSettings:Issuer"],
                audience: _configuration["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    public class LoginModel
    {
        public string Login { get; set; }
        public string Password { get; set; }
    }
}