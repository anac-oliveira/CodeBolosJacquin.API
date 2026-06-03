using CodeBolosJacquin.API.Interfaces;
using CodeBolosJacquin.API.ViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CodeBolosJacquin.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginsController : ControllerBase
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IConfiguration _configuration;

        public LoginsController(IUsuarioRepository usuarioRepository, IConfiguration configuration)
        {
            _usuarioRepository = usuarioRepository;
            _configuration = configuration;
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel login)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var usuarioBuscado = await _usuarioRepository.ValidarEmaileSenhaAsync(login);

                if (usuarioBuscado == null)
                    return NotFound("Email ou senha inválidos");
                // Definir o papel do usuário (exemplo: "Administrador")
                var papel = "Administrador";
                // Criar as claims para o token JWT
                var minhasClaims = new[]
                {
                    new Claim(JwtRegisteredClaimNames.Email, usuarioBuscado.Email),
                    new Claim(JwtRegisteredClaimNames.Jti,
                       usuarioBuscado.Id.ToString()),
                    new Claim(ClaimTypes.Role, papel),
                    new Claim("role", papel)
                };

                // Gerar o token JWT
                //chave de segurança do token
                var secretKey = _configuration["Jwt:Key"];

                //emissor do token
                var issuer = _configuration["Jwt:Issuer"];
                //audiencia do token
                var audience = _configuration["Jwt:Audience"];

                // Verificar se as configurações de JWT estão presentes
                if (string.IsNullOrWhiteSpace(secretKey) || 
                    string.IsNullOrWhiteSpace(issuer) ||
                    string.IsNullOrWhiteSpace(audience)
                    )
                {
                    return StatusCode(500, "Configurações de JWT ausente ou inválidas");
                }
                // Gerar a chave de segurança a partir da chave secreta
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
                // Gerar as credenciais de assinatura usando a chave e o algoritmo de hash
                var creds = new SigningCredentials(key,
                    SecurityAlgorithms.HmacSha256);

                // Gerar o token JWT
                var meuToken = new JwtSecurityToken
                    (
                       issuer : issuer, 
                       audience : audience,
                       claims : minhasClaims,
                       expires : DateTime.Now.AddHours(1),
                       signingCredentials : creds
                    );
                // Retornar o token JWT para o cliente
                return Ok(new
                {
                    Token = new JwtSecurityTokenHandler().WriteToken(meuToken),
                    Role = papel
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
