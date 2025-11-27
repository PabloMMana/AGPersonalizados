using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
// 🛑 CORREÇÃO AQUI: Referenciando a interface IEmailService na camada Domain
using AGPersonalizados.Domain.Interfaces;
using System.Threading.Tasks;

namespace AGPersonalizados.Infrastructure.Services
{
    // A classe agora referencia corretamente a interface IEmailService
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        // O construtor injeta a configuração (IConfiguration)
        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var mailSettings = _configuration.GetSection("MailSettings");

            // Leitura e validação da Porta
            if (!int.TryParse(mailSettings["Port"], out int port))
            {
                throw new InvalidOperationException("Porta SMTP inválida na configuração. Verifique appsettings.json.");
            }

            // Configuração do Cliente SMTP
            using (var smtpClient = new SmtpClient(mailSettings["SmtpServer"]))
            {
                smtpClient.Port = port;

                // CRÍTICO: Configuração de autenticação (causa o erro 5.7.0 se a senha for incorreta)
                smtpClient.Credentials = new NetworkCredential(mailSettings["SenderEmail"], mailSettings["Password"]);

                // CRÍTICO: Habilitar SSL para segurança (necessário pela maioria do    s servidores)
                smtpClient.EnableSsl = true;

                // Criação da Mensagem
                var mailMessage = new MailMessage
                {
                    From = new MailAddress(mailSettings["SenderEmail"]),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true,
                };
                mailMessage.To.Add(toEmail);

                // Envio
                await smtpClient.SendMailAsync(mailMessage);
            }
        }
    }
}