using AGPersonalizados.Domain.Entities;
using AGPersonalizados.Domain.Interfaces;
using AGPersonalizados.Infrastructure.Services;
using BCrypt.Net;

namespace AGPersonalizados.Application.Services
{
    public class LoginService
    {
        private readonly ILoginRepository _loginRepository;
        private readonly IEmailService _emailService;

        public LoginService(ILoginRepository loginRepository, IEmailService emailService)
        {
            _loginRepository = loginRepository;
            _emailService = emailService;
        }

        // Método para registrar um novo usuário
        public async Task Register(string email, string senha)
        {
            var loginExistente = await _loginRepository.GetByEmailAsync(email);
            if (loginExistente != null)
            {
                // Lança uma exceção se o e-mail já estiver em uso
                throw new InvalidOperationException("Este e-mail já está em uso.");
            }

            var login = new Login
            {
                Email = email,
                SenhaHash = BCrypt.Net.BCrypt.HashPassword(senha)
            };
            await _loginRepository.AddAsync(login);
        }

        // Método para autenticar um usuário
        public async Task<Login> Autenticar(string email, string senha)
        {
            var login = await _loginRepository.GetByEmailAsync(email);

            if (login == null)
            {
                return null;
            }

            if (BCrypt.Net.BCrypt.Verify(senha, login.SenhaHash))
            {
                return login;
            }

            return null;
        }

        
        public async Task<Login> GetLoginByEmail(string email)
        {
            return await _loginRepository.GetByEmailAsync(email);
        }

        public async Task GeneratePasswordResetTokenAndSendEmail(string email)
        {
            var login = await _loginRepository.GetByEmailAsync(email);

            if (login == null)
            {
               
                return;
            }

            var token = Guid.NewGuid().ToString();
            var tokenExpiration = DateTime.UtcNow.AddHours(2); // Token válido por 2 horas

            
            //login.ResetTokenExpiration = tokenExpiration;

            
            await _loginRepository.UpdateAsync(login);

           
            var resetLink = $"Sua API de Front-End para resetar a senha?token={token}";

            var subject = "Recuperação de Senha AGPersonalizados";
            var body = $"Clique no link a seguir para resetar sua senha: <a href='{resetLink}'>{resetLink}</a>";

            await _emailService.SendEmailAsync(login.Email, subject, body);
        }
    }
}