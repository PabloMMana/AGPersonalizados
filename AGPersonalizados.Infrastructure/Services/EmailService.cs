using AGPersonalizados.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace AGPersonalizados.Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var mailSettings = _configuration.GetSection("MailSettings");

            if (!int.TryParse(mailSettings["Port"], out int port))
            {
                throw new InvalidOperationException("Porta SMTP inválida na configuração. Verifique appsettings.json.");
            }

            // Uso do 'using' para o SmtpClient
            using (var smtpClient = new SmtpClient(mailSettings["SmtpServer"]))
            {
                smtpClient.Port = port;

                // PONTO CRÍTICO: Credenciais (certifique-se de que a senha é a "App Password" se usar 2FA)
                smtpClient.Credentials = new NetworkCredential(mailSettings["SenderEmail"], mailSettings["Password"]);

                smtpClient.EnableSsl = true;

                // REMOVEMOS A LINHA PROBLEMÁTICA: smtpClient.ServicePoint.SecurityProtocol = ...
                // Não é mais necessário, pois causa o erro CS0103.

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(mailSettings["SenderEmail"]),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true,
                };
                mailMessage.To.Add(toEmail);

                await smtpClient.SendMailAsync(mailMessage);
            }
        }
    }
}