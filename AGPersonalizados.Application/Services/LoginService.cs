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
                // Segurança: Sair discretamente
                return;
            }

            var token = Guid.NewGuid().ToString();
            var tokenExpiration = DateTime.UtcNow.AddHours(2); // Token válido por 2 horas

            // 🛑 1. ARMAZENAR TOKEN E EXPIRAÇÃO (Ajuste obrigatório para o reset funcionar)
            login.ResetToken = token; // Assumindo que você adicionou a coluna 'ResetToken' na entidade Login
            login.ResetTokenExpiration = tokenExpiration; // Assumindo que você adicionou a coluna 'ResetTokenExpiration'

            await _loginRepository.UpdateAsync(login);

            // 🛑 2. MUDANÇA CRÍTICA: Construção CORRETA da URL

            // 🔔 SUBSTITUA ESTE VALOR PELA URL REAL DO SEU FRONTEND (React, Angular, etc.)
            var frontendUrlBase = "http://localhost:3000";

            // O link agora aponta para a rota de reset do seu FRONTEND e inclui email e token
            var resetLink = $"{frontendUrlBase}/reset-password?email={login.Email}&token={token}";

            // 🛑 3. MUDANÇA CRÍTICA: HTML do Corpo do E-mail
            var subject = "Recuperação de Senha AGPersonalizados";

            // O corpo agora usa o link completo e está formatado em HTML
            var body = $@"
        <html>
        <body>
            <p>Olá,</p>
            <p>Você solicitou uma redefinição de senha. Clique no link abaixo para criar uma nova senha:</p>
            <p><a href='{resetLink}'>**CLIQUE AQUI PARA REDEFINIR SUA SENHA**</a></p>
            <p>Se o link acima não funcionar, copie e cole o seguinte endereço no seu navegador: {resetLink}</p>
            <p style='margin-top: 20px;'>Este link expirará em 2 horas. Se você não solicitou esta redefinição, ignore este e-mail.</p>
        </body>
        </html>";

            await _emailService.SendEmailAsync(login.Email, subject, body);
        }

        public async Task ResetPassword(string email, string token, string newPassword)
        {
            var login = await _loginRepository.GetByEmailAsync(email);

            // 1. Validação do Usuário, Token e Expiração
            if (login == null)
            {
                throw new InvalidOperationException("Usuário não encontrado.");
            }

            // Verificação do Token
            if (login.ResetToken != token)
            {
                throw new InvalidOperationException("Token de redefinição inválido.");
            }

            // Verificação de Expiração
            if (login.ResetTokenExpiration <= DateTime.UtcNow)
            {
                // Limpar o token expirado para evitar futuras tentativas
                login.ResetToken = null;
                login.ResetTokenExpiration = null;
                await _loginRepository.UpdateAsync(login);

                throw new InvalidOperationException("O link de redefinição expirou. Por favor, solicite um novo.");
            }

            // 2. Hash da nova senha e atualização
            login.SenhaHash = BCrypt.Net.BCrypt.HashPassword(newPassword);

            // 3. Limpar os campos de token para evitar reuso
            login.ResetToken = null;
            login.ResetTokenExpiration = null;

            // 4. Salvar as alterações
            await _loginRepository.UpdateAsync(login);
        }
    }
}