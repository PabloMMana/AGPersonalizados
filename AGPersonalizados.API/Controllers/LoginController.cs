using AGPersonalizados.API.Models;
using AGPersonalizados.Application.Services;
using AGPersonalizados.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AGPersonalizados.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly LoginService _loginService;

        public LoginController(LoginService loginService)
        {
            _loginService = loginService;
        }

        [HttpPost("autenticar")]
        public async Task<IActionResult> Autenticar([FromBody] Login login)
        {
            var loginAutenticado = await _loginService.Autenticar(login.Email, login.SenhaHash);
            if (loginAutenticado == null)
            {
                return Unauthorized("Credenciais inválidas.");
            }

            // Gerar token JWT
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes("SUA_CHAVE_SECRETA_MUITO_LONGA_E_SEGURA_AQUI_256_BITS");
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                  new Claim(ClaimTypes.Name, loginAutenticado.Id.ToString())

                }),
                Expires = DateTime.UtcNow.AddHours(2),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(token);

            return Ok(new { Token = tokenString });
        }
        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar([FromBody] RegistroLoginDto registro)
        {
            if (string.IsNullOrEmpty(registro.Email) || string.IsNullOrEmpty(registro.Senha))
            {
                return BadRequest("Email e senha são obrigatórios.");
            }

            try
            {
                await _loginService.Register(registro.Email, registro.Senha);
                return StatusCode(201, "Usuário registrado com sucesso.");
            }
            catch (InvalidOperationException ex)
            {
               
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                // Captura outros erros inesperados
                return BadRequest($"Falha ao registrar usuário: {ex.Message}");
            }
        }

        [HttpPost("esqueci-senha")]
        public async Task<IActionResult> EsqueciSenha([FromBody] EmailRequestModel model)
        {
            if (model == null || string.IsNullOrEmpty(model.Email))
            {
                return BadRequest("O e-mail é obrigatório.");
            }

            // Passar o email da propriedade do modelo para o Service
            await _loginService.GeneratePasswordResetTokenAndSendEmail(model.Email);

            // Retorna OK mesmo se o e-mail não existir para evitar vazamento de informações.
            return Ok("Se o e-mail estiver cadastrado, instruções de recuperação de senha foram enviadas.");
        }

        [HttpPost("resetar-senha")]
        public async Task<IActionResult> ResetarSenha([FromBody] ResetPasswordRequestModel model)
        {
            if (string.IsNullOrEmpty(model.NewPassword) || string.IsNullOrEmpty(model.Token))
            {
                return BadRequest("Senha e Token são obrigatórios.");
            }

            try
            {
                // Chama o Service para validar o token e atualizar a senha
                await _loginService.ResetPassword(model.Email, model.Token, model.NewPassword);

                return Ok("Senha redefinida com sucesso.");
            }
            catch (InvalidOperationException ex)
            {
                // Retorna erro 400 se o token for inválido, expirado ou o usuário não for encontrado
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "Erro interno ao processar a redefinição de senha.");
            }
        }

    }
}